# Equipment Lending System

A Windows Forms desktop app for managing university lab equipment loans: register students and equipment, lend, return and track overdue loans. Built as a team project.

## Tech Stack
C#, .NET 10, Windows Forms. Data is kept in memory and resets when the app closes.

## Architecture
- `Models/`: Student, Equipment, Loan.
- `Services/LabService.cs`: lending rules.
- `Validators/`: input validation.
- `UI/MainForm.cs`: user interface.

## Getting Started
Requirements: Windows and the .NET 10 SDK.

```powershell
dotnet run
```