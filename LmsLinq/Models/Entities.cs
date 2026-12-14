namespace LmsLinq.Models;

// ===== academic =====
public sealed class Department
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
}

public sealed class AcademicProgram
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public byte DurationTerms { get; set; }
    public decimal RequiredCredits { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
}

public sealed class Course
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public decimal CreditHours { get; set; }
    public decimal PassingScore { get; set; } = 60;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class ProgramCourse
{
    public long Id { get; set; }
    public int ProgramId { get; set; }
    public int CourseId { get; set; }
    public byte? RecommendedTerm { get; set; }
    public bool IsRequired { get; set; } = true;
}

public sealed class CoursePrerequisite
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public int PrerequisiteCourseId { get; set; }
    public decimal MinimumGradePercent { get; set; } = 60;
}

// ===== identity =====
public sealed class User
{
    public long Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Status { get; set; }
    public bool IsDeleted { get; set; }
}

public sealed class Role
{
    public short Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public bool IsDeleted { get; set; }
}

public sealed class UserRole
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public short RoleId { get; set; }
    public DateTime AssignedAtUtc { get; set; }
    public long? AssignedByUserId { get; set; }
    public bool IsDeleted { get; set; }
}

public sealed class StudentProfile
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string StudentNumber { get; set; } = "";
    public DateOnly AdmissionDate { get; set; }
    public DateOnly? ExpectedGraduationDate { get; set; }
    public decimal? CurrentGpa { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

public sealed class InstructorProfile
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string EmployeeNumber { get; set; } = "";
    public int DepartmentId { get; set; }
    public DateOnly HireDate { get; set; }
    public string? AcademicTitle { get; set; }
    public string? Biography { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

public sealed class ProgramMembership
{
    public long Id { get; set; }
    public long StudentId { get; set; }
    public int ProgramId { get; set; }
    public DateTime JoinedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EndedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
}

// ===== delivery =====
public sealed class AcademicTerm
{
    public int Id { get; set; }
    public short AcademicYear { get; set; }
    public string TermCode { get; set; } = "";
    public string Name { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateOnly RegistrationStartDate { get; set; }
    public DateOnly RegistrationEndDate { get; set; }
    public byte Status { get; set; }
}

public sealed class Section
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public int TermId { get; set; }
    public string SectionCode { get; set; } = "";
    public short Capacity { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte DeliveryMode { get; set; }
    public byte Status { get; set; }
}

public sealed class SectionInstructor
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public long InstructorId { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime AssignedAtUtc { get; set; }
}

public sealed class SectionMeetingSlot
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public char DayCode { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}

public sealed class Enrollment
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public long StudentId { get; set; }
    public byte EnrollmentStatusId { get; set; }
    public DateTime EnrolledAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public decimal? FinalScore { get; set; }
    public string? FinalGrade { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public long ProgramMembershipId { get; set; }
    public int? WaitlistPosition { get; set; }
}

// ===== content =====
public sealed class CourseModule
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public short SortOrder { get; set; }
    public bool IsPublished { get; set; }
}

public sealed class Lesson
{
    public long Id { get; set; }
    public long ModuleId { get; set; }
    public string Title { get; set; } = "";
    public string? ContentHtml { get; set; }
    public short? EstimatedMinutes { get; set; }
    public short SortOrder { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
}

public sealed class LessonVersion
{
    public long Id { get; set; }
    public long LessonId { get; set; }
    public int VersionNumber { get; set; }
    public string Title { get; set; } = "";
    public string? ContentHtml { get; set; }
    public short? EstimatedMinutes { get; set; }
    public string? ChangeNote { get; set; }
    public DateTime PublishedAtUtc { get; set; }
    public long PublishedByUserId { get; set; }
    public bool IsCurrent { get; set; }
}

public sealed class LearningResource
{
    public long Id { get; set; }
    public long LessonId { get; set; }
    public string Title { get; set; } = "";
    public string? ResourceUrl { get; set; }
    public string? StorageKey { get; set; }
    public short SortOrder { get; set; }
    public bool IsDownloadable { get; set; }
    public byte ResourceType { get; set; }
}

public sealed class LearningResourceVersion
{
    public long Id { get; set; }
    public long LearningResourceId { get; set; }
    public int VersionNumber { get; set; }
    public string Title { get; set; } = "";
    public byte ResourceType { get; set; }
    public string? ResourceUrl { get; set; }
    public string? StorageKey { get; set; }
    public bool IsDownloadable { get; set; }
    public string? ChangeNote { get; set; }
    public DateTime PublishedAtUtc { get; set; }
    public long PublishedByUserId { get; set; }
    public bool IsCurrent { get; set; }
}

// ===== assessment =====
public sealed class Question
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public string Prompt { get; set; } = "";
    public string? Explanation { get; set; }
    public decimal DefaultPoints { get; set; }
    public bool IsActive { get; set; } = true;
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte QuestionType { get; set; }
}

public sealed class QuestionChoice
{
    public long Id { get; set; }
    public long QuestionId { get; set; }
    public string ChoiceText { get; set; } = "";
    public bool IsCorrect { get; set; }
    public short SortOrder { get; set; }
}

public sealed class Assessment
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public byte AssessmentTypeId { get; set; }
    public string Title { get; set; } = "";
    public string? Instructions { get; set; }
    public decimal MaximumScore { get; set; }
    public decimal WeightPercent { get; set; }
    public byte MaximumAttempts { get; set; } = 1;
    public short? DurationMinutes { get; set; }
    public DateTime? AvailableFromUtc { get; set; }
    public DateTime? AvailableUntilUtc { get; set; }
    public bool IsPublished { get; set; }
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

public sealed class AssessmentQuestion
{
    public long Id { get; set; }
    public long AssessmentId { get; set; }
    public long QuestionId { get; set; }
    public decimal Points { get; set; }
    public short SortOrder { get; set; }
}

public sealed class AssessmentAttempt
{
    public long Id { get; set; }
    public long AssessmentId { get; set; }
    public long EnrollmentId { get; set; }
    public byte AttemptNumber { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? GradedAtUtc { get; set; }
    public decimal? Score { get; set; }
    public long? GradedByUserId { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Status { get; set; } = 1;
}

public sealed class AttemptAnswer
{
    public long Id { get; set; }
    public long AssessmentAttemptId { get; set; }
    public long QuestionId { get; set; }
    public long? SelectedChoiceId { get; set; }
    public string? AnswerText { get; set; }
    public decimal? AwardedPoints { get; set; }
    public string? Feedback { get; set; }
    public DateTime AnsweredAtUtc { get; set; }
}

// ===== attendance =====
public sealed class AttendanceSession
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public DateOnly SessionDate { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public string? Topic { get; set; }
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class AttendanceRecord
{
    public long Id { get; set; }
    public long AttendanceSessionId { get; set; }
    public long EnrollmentId { get; set; }
    public byte AttendanceStatusId { get; set; }
    public short MinutesLate { get; set; }
    public string? Notes { get; set; }
    public long RecordedByUserId { get; set; }
    public DateTime RecordedAtUtc { get; set; }
}

// ===== communication =====
public sealed class Announcement
{
    public long Id { get; set; }
    public long? SectionId { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public byte Status { get; set; }
}

// ===== finance =====
public sealed class Invoice
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public long StudentId { get; set; }
    public int TermId { get; set; }
    public string CurrencyCode { get; set; } = "EGP";
    public DateTime? IssuedAtUtc { get; set; }
    public DateTime? DueAtUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Status { get; set; }
}

public sealed class InvoiceItem
{
    public long Id { get; set; }
    public long InvoiceId { get; set; }
    public string Description { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? LineAmount { get; set; }
    public long? EnrollmentId { get; set; }
    public byte ItemType { get; set; }
}

public sealed class Payment
{
    public long Id { get; set; }
    public long InvoiceId { get; set; }
    public byte PaymentMethodId { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "EGP";
    public string? ExternalReference { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Kind { get; set; }
    public byte Status { get; set; }
}

// ===== operations =====
public sealed class AuditLog
{
    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public long? ActorUserId { get; set; }
    public string ActionCode { get; set; } = "";
    public string EntitySchema { get; set; } = "";
    public string EntityName { get; set; } = "";
    public string EntityKey { get; set; } = "";
    public Guid? CorrelationId { get; set; }
    public string? OldValuesJson { get; set; }
    public string? NewValuesJson { get; set; }
    public string? ClientIpAddress { get; set; }
}

// ===== ref =====
public sealed class AssessmentType
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal? DefaultWeightPercent { get; set; }
    public bool IsActive { get; set; } = true;
    public short SortOrder { get; set; }
    public byte DefaultMaximumAttempts { get; set; }
    public bool IsProctored { get; set; }
}

public sealed class AttendanceStatus
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool CountsAsPresent { get; set; }
    public bool IsActive { get; set; } = true;
    public short SortOrder { get; set; }
    public bool RequiresReason { get; set; }
}

public sealed class EnrollmentStatus
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public bool IsFinal { get; set; }
    public short SortOrder { get; set; }
    public bool CountsTowardCapacity { get; set; }
    public bool AllowsAttendance { get; set; }
}

public sealed class PaymentMethod
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool RequiresReference { get; set; }
    public bool IsActive { get; set; } = true;
    public short SortOrder { get; set; }
    public bool IsOnline { get; set; }
}
