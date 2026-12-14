using LmsLinq;
using LmsLinq.Data;

var db = LmsDb.CreateSeeded(seed: 42);
db.PrintCounts();
Console.WriteLine();
LinqOperatorSmoke.Run(db);
Console.WriteLine();

// Prefer navigations (e.g. e.Section.Course) — joins still work via FK ids.

// TODO 1: Where / OrderBy — students with GPA >= 3.7 (use s.User navigations)
// TODO 2: GroupBy — AssessmentsList by AssessmentType (a.AssessmentType)
// TODO 3: Average — AssessmentAttempt.Score per Course.Code (via attempt.Enrollment.Section.Course)
// TODO 4: Sections with zero enrollments (s.Enrollments.Count == 0)
// TODO 5: Distinct / Intersect — last names (UserList)
// TODO 6: Sum / Any / All — unpaid invoices and active courses
// TODO 7: SelectMany — enrollments for each student (s.Enrollments)
// TODO 8: Take / Skip / Chunk — page students

Console.WriteLine("Write your LINQ quizzes above using db.*List — smoke test already verified operator coverage.");
