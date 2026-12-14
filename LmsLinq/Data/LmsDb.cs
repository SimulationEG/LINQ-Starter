using LmsLinq.Models;

namespace LmsLinq.Data;

/// <summary>
/// In-memory LMS database. Query any list with LINQ (Where, Select, Join, GroupBy, ...).
/// </summary>
public sealed class LmsDb
{
    // ---- academic ----
    public List<Department> DepartmentList { get; } = [];
    public List<AcademicProgram> ProgramList { get; } = [];
    public List<Course> CourseList { get; } = [];
    public List<ProgramCourse> ProgramCourseList { get; } = [];
    public List<CoursePrerequisite> CoursePrerequisiteList { get; } = [];

    // ---- identity ----
    public List<User> UserList { get; } = [];
    public List<Role> RoleList { get; } = [];
    public List<UserRole> UserRoleList { get; } = [];
    public List<StudentProfile> StudentList { get; } = [];
    public List<InstructorProfile> InstructorList { get; } = [];
    public List<ProgramMembership> ProgramMembershipList { get; } = [];

    // ---- delivery ----
    public List<AcademicTerm> AcademicTermList { get; } = [];
    public List<Section> SectionList { get; } = [];
    public List<SectionInstructor> SectionInstructorList { get; } = [];
    public List<SectionMeetingSlot> SectionMeetingSlotList { get; } = [];
    public List<Enrollment> EnrollmentList { get; } = [];

    // ---- content ----
    public List<CourseModule> CourseModuleList { get; } = [];
    public List<Lesson> LessonList { get; } = [];
    public List<LessonVersion> LessonVersionList { get; } = [];
    public List<LearningResource> LearningResourceList { get; } = [];
    public List<LearningResourceVersion> LearningResourceVersionList { get; } = [];

    // ---- assessment ----
    public List<Question> QuestionList { get; } = [];
    public List<QuestionChoice> QuestionChoiceList { get; } = [];
    public List<Assessment> AssessmentsList { get; } = [];
    public List<AssessmentQuestion> AssessmentQuestionList { get; } = [];
    public List<AssessmentAttempt> AssessmentAttemptList { get; } = [];
    public List<AttemptAnswer> AttemptAnswerList { get; } = [];

    // ---- attendance ----
    public List<AttendanceSession> AttendanceSessionList { get; } = [];
    public List<AttendanceRecord> AttendanceRecordList { get; } = [];

    // ---- communication ----
    public List<Announcement> AnnouncementList { get; } = [];

    // ---- finance ----
    public List<Invoice> InvoiceList { get; } = [];
    public List<InvoiceItem> InvoiceItemList { get; } = [];
    public List<Payment> PaymentList { get; } = [];

    // ---- operations ----
    public List<AuditLog> AuditLogList { get; } = [];

    // ---- ref ----
    public List<AssessmentType> AssessmentTypeList { get; } = [];
    public List<AttendanceStatus> AttendanceStatusList { get; } = [];
    public List<EnrollmentStatus> EnrollmentStatusList { get; } = [];
    public List<PaymentMethod> PaymentMethodList { get; } = [];

    public static LmsDb CreateSeeded(int? seed = 42)
    {
        var db = new LmsDb();
        LmsSeeder.Seed(db, seed ?? 42);
        return db;
    }

    public void PrintCounts()
    {
        Console.WriteLine("=== LmsDb row counts ===");
        Console.WriteLine($"Departments:              {DepartmentList.Count}");
        Console.WriteLine($"Programs:                 {ProgramList.Count}");
        Console.WriteLine($"Courses:                  {CourseList.Count}");
        Console.WriteLine($"Users:                    {UserList.Count}");
        Console.WriteLine($"StudentList:              {StudentList.Count}");
        Console.WriteLine($"InstructorList:           {InstructorList.Count}");
        Console.WriteLine($"Sections:                 {SectionList.Count}");
        Console.WriteLine($"Enrollments:              {EnrollmentList.Count}");
        Console.WriteLine($"AssessmentsList:          {AssessmentsList.Count}");
        Console.WriteLine($"AssessmentAttempts:       {AssessmentAttemptList.Count}");
        Console.WriteLine($"AttemptAnswers:           {AttemptAnswerList.Count}");
        Console.WriteLine($"AttendanceRecords:        {AttendanceRecordList.Count}");
        Console.WriteLine($"Invoices:                 {InvoiceList.Count}");
        Console.WriteLine($"Payments:                 {PaymentList.Count}");
        Console.WriteLine($"Lessons:                  {LessonList.Count}");
        Console.WriteLine($"Questions:                {QuestionList.Count}");
        Console.WriteLine($"Announcements:            {AnnouncementList.Count}");
        Console.WriteLine($"AuditLogs:                {AuditLogList.Count}");
    }
}
