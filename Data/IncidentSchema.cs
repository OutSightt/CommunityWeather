using Microsoft.EntityFrameworkCore;

namespace CommunityWeather.Data;

public static class IncidentSchema
{
    /// <summary>
    /// EnsureCreated does nothing when the database already exists, so a database made before the incident
    /// feature would have no IncidentReports table. This creates it when missing and does nothing otherwise.
    /// </summary>
    public static void EnsureTable(AppDbContext db)
    {
        db.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS IncidentReports (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    UserId      INT          NOT NULL,
    Title       VARCHAR(150) NOT NULL,
    HazardType  VARCHAR(50)  NOT NULL,
    Severity    VARCHAR(10)  NOT NULL,
    Location    VARCHAR(200) NOT NULL,
    Description TEXT         NOT NULL,
    Latitude    DOUBLE NULL,
    Longitude   DOUBLE NULL,
    Status      VARCHAR(12)  NOT NULL,
    AdminNote   VARCHAR(500) NULL,
    CreatedAt   DATETIME(6)  NOT NULL,
    UpdatedAt   DATETIME(6)  NOT NULL,
    ReviewedAt  DATETIME(6)  NULL,
    KEY IX_IncidentReports_UserId_CreatedAt (UserId, CreatedAt),
    KEY IX_IncidentReports_Status_CreatedAt (Status, CreatedAt),
    CONSTRAINT FK_IncidentReports_Users_UserId FOREIGN KEY (UserId) REFERENCES Users (Id)
)");
    }
}
