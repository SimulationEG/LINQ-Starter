# LINQ-Starter

https://github.com/SimulationEG/LINQ-Starter

Same realistic LMS data as [LINQ](https://github.com/SimulationEG/LINQ). Write your quizzes in `Program.cs`.

```bash
dotnet run --project LmsLinq -c Release
var db = LmsDb.CreateSeeded(42);
// db.StudentList, db.AssessmentsList, db.EnrollmentList, ...
```
