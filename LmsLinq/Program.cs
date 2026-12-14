using LmsLinq;
using LmsLinq.Data;

var db = LmsDb.CreateSeeded(seed: 42);
db.PrintCounts();
Console.WriteLine();
LinqOperatorSmoke.Run(db);
Console.WriteLine();

// TODO 1: Where / OrderBy — students with GPA >= 3.7 (join StudentList + UserList)
// TODO 2: GroupBy — AssessmentsList by AssessmentType
// TODO 3: Average — AssessmentAttempt.Score per Course.Code (Join chain)
// TODO 4: GroupJoin + DefaultIfEmpty — sections with zero enrollments
// TODO 5: Distinct / Intersect — last names
// TODO 6: Sum / Any / All — unpaid invoices and active courses
// TODO 7: SelectMany — enrollments for each student
// TODO 8: Take / Skip / Chunk — page students

Console.WriteLine("Write your LINQ quizzes above using db.*List — smoke test already verified operator coverage.");
