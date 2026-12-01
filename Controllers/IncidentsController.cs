using System.Security.Claims;
using CommunityWeather.Data;
using CommunityWeather.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommunityWeather.Controllers;

/// <summary>
/// Core feature: hazard incident reports. Residents file and manage their own reports while they are
/// still pending; administrators review every report. Only signed-in users can reach this controller.
/// </summary>
[Authorize]
public class IncidentsController : Controller
{
    private const int MaxPendingPerResident = 5;

    private readonly AppDbContext _db;

    public IncidentsController(AppDbContext db) => _db = db;

    private int CurrentUserId() =>
        int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

    // ---------- Read ----------

    /// <summary>Residents see their own reports. Administrators see every report.</summary>
    public async Task<IActionResult> Index(string? status, string? hazard, string? q)
    {
        var isAdmin = User.IsInRole(Roles.Admin);
        var query = _db.IncidentReports.AsNoTracking().Include(r => r.User).AsQueryable();
        if (!isAdmin)
        {
            var me = CurrentUserId();
            query = query.Where(r => r.UserId == me);
        }

        if (!string.IsNullOrWhiteSpace(status) && Lookups.IncidentStatuses.Contains(status))
            query = query.Where(r => r.Status == status);
        if (!string.IsNullOrWhiteSpace(hazard) && Lookups.Hazards.Contains(hazard))
            query = query.Where(r => r.HazardType == hazard);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(r => r.Title.Contains(term) || r.Location.Contains(term));
        }

        ViewBag.Status = status;
        ViewBag.Hazard = hazard;
        ViewBag.Q = q;
        ViewBag.IsAdmin = isAdmin;
        return View(await query.OrderByDescending(r => r.CreatedAt).ToListAsync());
    }

    /// <summary>Verified reports, visible to every signed-in user. The reporter's identity is not shown.</summary>
    public async Task<IActionResult> Community()
    {
        var items = await _db.IncidentReports.AsNoTracking()
            .Where(r => r.Status == "Verified")
            .OrderByDescending(r => r.ReviewedAt).ThenByDescending(r => r.CreatedAt)
            .Take(50).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var report = await _db.IncidentReports.AsNoTracking().Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (report == null) return NotFound();
        if (!CanView(report)) return Forbid();
        return View(report);
    }

    // ---------- Create (residents) ----------

    [Authorize(Roles = Roles.Resident)]
    public IActionResult Create() => View(new IncidentFormViewModel());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Resident)]
    public async Task<IActionResult> Create(IncidentFormViewModel model)
    {
        var me = CurrentUserId();
        if (await _db.IncidentReports.CountAsync(r => r.UserId == me && r.Status == "Pending") >= MaxPendingPerResident)
            ModelState.AddModelError("", $"You already have {MaxPendingPerResident} reports waiting for review. Wait for a review or delete one first.");
        if (!ModelState.IsValid) return View(model);

        var report = new IncidentReport { UserId = me };
        Apply(report, model);
        _db.IncidentReports.Add(report);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Report submitted. An administrator will review it.";
        return RedirectToAction(nameof(Details), new { id = report.Id });
    }

    // ---------- Update (owner, only while pending) ----------

    [Authorize(Roles = Roles.Resident)]
    public async Task<IActionResult> Edit(int id)
    {
        var report = await _db.IncidentReports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        if (report == null) return NotFound();
        if (report.UserId != CurrentUserId()) return Forbid();
        if (report.Status != "Pending")
        {
            TempData["Warning"] = "Only reports that are still pending can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(new IncidentFormViewModel
        {
            Id = report.Id, Title = report.Title, HazardType = report.HazardType, Severity = report.Severity,
            Location = report.Location, Description = report.Description,
            Latitude = report.Latitude, Longitude = report.Longitude
        });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Resident)]
    public async Task<IActionResult> Edit(int id, IncidentFormViewModel model)
    {
        var report = await _db.IncidentReports.FirstOrDefaultAsync(r => r.Id == id);
        if (report == null) return NotFound();
        if (report.UserId != CurrentUserId()) return Forbid();
        if (report.Status != "Pending")
        {
            TempData["Warning"] = "Only reports that are still pending can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        model.Id = id;
        if (!ModelState.IsValid) return View(model);

        Apply(report, model);
        await _db.SaveChangesAsync();
        TempData["Message"] = "Report updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------- Review (administrators) ----------

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Review(int id, string status, string? adminNote)
    {
        var report = await _db.IncidentReports.FirstOrDefaultAsync(r => r.Id == id);
        if (report == null) return NotFound();
        if (!Lookups.IncidentStatuses.Contains(status)) return BadRequest();

        var note = adminNote?.Trim();
        if (note is { Length: > 500 })
        {
            TempData["Warning"] = "The note must be 500 characters or fewer.";
            return RedirectToAction(nameof(Details), new { id });
        }
        if (status == "Rejected" && string.IsNullOrEmpty(note))
        {
            TempData["Warning"] = "Add a short note explaining why the report is rejected.";
            return RedirectToAction(nameof(Details), new { id });
        }

        report.Status = status;
        report.AdminNote = string.IsNullOrEmpty(note) ? null : note;
        report.ReviewedAt = status == "Pending" ? null : DateTime.Now;
        report.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Report marked as {status.ToLowerInvariant()}.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------- Delete ----------

    /// <summary>The owner may delete a pending report. An administrator may delete any report.</summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var report = await _db.IncidentReports.FirstOrDefaultAsync(r => r.Id == id);
        if (report == null) return NotFound();

        var isAdmin = User.IsInRole(Roles.Admin);
        if (!isAdmin)
        {
            if (report.UserId != CurrentUserId()) return Forbid();
            if (report.Status != "Pending")
            {
                TempData["Warning"] = "Only reports that are still pending can be deleted.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        _db.IncidentReports.Remove(report);
        await _db.SaveChangesAsync();
        TempData["Message"] = "Report deleted.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Helpers ----------

    private bool CanView(IncidentReport report) =>
        User.IsInRole(Roles.Admin) || report.UserId == CurrentUserId();

    private static void Apply(IncidentReport report, IncidentFormViewModel m)
    {
        report.Title = m.Title.Trim();
        report.HazardType = m.HazardType;
        report.Severity = m.Severity;
        report.Location = m.Location.Trim();
        report.Description = m.Description.Trim();
        report.Latitude = m.Latitude;
        report.Longitude = m.Longitude;
        report.UpdatedAt = DateTime.Now;
    }
}
