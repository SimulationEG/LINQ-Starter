using LmsLinq.Data;

// LINQ Starter — write your queries below. Data is already seeded.
var db = LmsDb.CreateSeeded(seed: 42);
db.PrintCounts();
Console.WriteLine();

// TODO 1: List student numbers with GPA >= 3.7 (join StudentList + UserList)
// TODO 2: Group AssessmentsList by AssessmentType and print counts
// TODO 3: Average AssessmentAttempt.Score per Course.Code
// TODO 4: Sections with the most active enrollments (EnrollmentStatusId == 1)
// TODO 5: Students with unpaid invoice balance (TotalAmount - PaidAmount > 0)

Console.WriteLine("Write your LINQ queries in Program.cs using db.*List properties.");
