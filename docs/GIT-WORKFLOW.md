# Git workflow for this submission

Use your own repository and let Git record the real commit times. Do not change commit dates or history. The graders verify the deadline from commit history, and anything pushed after the deadline counts as late.

## One-time setup (skip what you already have)
```bash
git init
git remote add origin https://github.com/<your-username>/<your-repo>.git
git add .gitignore README.md CommunityWeather.csproj
git commit -m "Add project skeleton, README and git ignore rules"
git branch -M main
git push -u origin main
```
Check that `appsettings.Local.json` does not appear in `git status`. It holds your passwords and API keys.

## One branch and pull request per feature
```bash
# 1. Registration
git checkout -b feature/user-registration
git add Models Data Services/AccountService.cs Services/PasswordHelper.cs Views/Account/Register.cshtml Program.cs
git commit -m "Add user model, password hashing and registration with duplicate-email check"
git push -u origin feature/user-registration
```
Open a pull request on GitHub, merge it, then:
```bash
git checkout main && git pull
# 2. Login and logout
git checkout -b feature/login-logout
git add Controllers/AccountController.cs Views/Account
git commit -m "Add login with lockout, secure cookie session and logout"
git push -u origin feature/login-logout
# open and merge the pull request, then
git checkout main && git pull
# 3. Role-based dashboards
git checkout -b feature/role-based-dashboards
git add Controllers Views docs
git commit -m "Add resident and administrator dashboards, role-based menus and user management"
git push -u origin feature/role-based-dashboards
# open and merge the pull request
```
Adjust the file lists so each commit holds what it describes (`git status` shows what is left). Small, honest commits are better than one big one.

Put the branch names and pull request links in section "Branches and pull requests" of the completion report.

---

# Branching strategy from Nov 28, 2026 (core feature)

`main` holds stable code only. Never commit to it directly. Work goes `feature/*` then a pull request into `develop`, and `develop` then goes into `main` by pull request. Do not delete merged feature branches. Let Git record real commit times and never change history.

## 0. Make sure main is up to date and create develop (once)
```bash
git checkout main
git pull
git checkout -b develop
git push -u origin develop
```
On GitHub, check that `develop` exists.

## 1. First feature branch: database layer
```bash
git checkout develop
git checkout -b feature/incident-reports-data
git add Models/IncidentReport.cs Models/Lookups.cs Models/ViewModels.cs Data database Program.cs
git commit -m "Add IncidentReport model, user foreign key and table creation for existing databases"
git push -u origin feature/incident-reports-data
```
On GitHub: open a pull request from `feature/incident-reports-data` into **develop**, then merge it. Copy the pull request link.

## 2. Second feature branch: controller, pages and dashboards
```bash
git checkout develop
git pull
git checkout -b feature/incident-reports-ui
git add Controllers Views docs
git commit -m "Add incident reporting: submit, edit, delete, admin review, verified list and dashboard widgets"
git push -u origin feature/incident-reports-ui
```
Open a pull request into **develop** and merge it.

## 3. Release develop into main
On GitHub open a pull request with base **main** and compare **develop**, then merge it. Merge only after you ran the app and the test table in `docs/CORE-FEATURE.md` passes.

## 4. Progress report
After the merge, put the final report PDF in `docs/` using a small branch such as `feature/progress-report` and merge it the same way (feature, develop, main). Fill in the commit and pull request links. Commit link format: `https://github.com/<user>/<repo>/commit/<hash>` (find the hash with `git log --oneline`). Pull request format: `https://github.com/<user>/<repo>/pull/<number>`.
