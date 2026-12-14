# LINQ-Starter

https://github.com/SimulationEG/LINQ-Starter

Same realistic LMS data as [LINQ](https://github.com/SimulationEG/LINQ). Write your quizzes in `LmsLinq/Program.cs`.

## Open in Visual Studio (students)

1. Install **Visual Studio 2022 or 2026** with **.NET desktop development** (+ **.NET 10 SDK**).
2. Clone:

```bash
git clone https://github.com/SimulationEG/LINQ-Starter.git
cd LINQ-Starter
```

3. Double-click **`LmsLinq.sln`**. Accept any **`.vsconfig`** prompt for missing components.
4. Press **F5**. Solve the TODOs in `LmsLinq/Program.cs`.

### CLI

```bash
dotnet run --project LmsLinq -c Release
```

```csharp
var db = LmsDb.CreateSeeded(42);
// db.StudentList, db.AssessmentsList, db.EnrollmentList, ...
// Navigations are filled after seed: e.Section.Course.Title, s.User.FirstName, ...
```
