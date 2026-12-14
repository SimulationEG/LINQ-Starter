using LmsLinq.Models;

namespace LmsLinq.Data;

/// <summary>
/// Seeds a large in-memory LMS dataset (deterministic when using a fixed seed).
/// </summary>
public static class LmsSeeder
{
    private static readonly string[] FirstNames =
    [
        "Ahmed", "Sara", "Omar", "Nour", "Youssef", "Mariam", "Hassan", "Layla", "Karim", "Farida",
        "Mostafa", "Hana", "Ali", "Dina", "Tarek", "Salma", "Mahmoud", "Rana", "Ibrahim", "Yasmin",
        "Khaled", "Mona", "Amr", "Heba", "Walid", "Nada", "Sherif", "Aya", "Bassem", "Reem"
    ];

    private static readonly string[] LastNames =
    [
        "Hassan", "Ali", "Ibrahim", "Mahmoud", "Said", "Farouk", "Nabil", "Osman", "Gamal", "Fathy",
        "Saleh", "Kamel", "Rashid", "Zaki", "Mansour", "Adel", "Samir", "Hegazy", "Younis", "Shawky"
    ];

    private static readonly string[] DeptCodes = ["CS", "IS", "SE", "AI", "IT", "DS", "CY", "BA"];
    private static readonly string[] DeptNames =
    [
        "Computer Science", "Information Systems", "Software Engineering", "Artificial Intelligence",
        "Information Technology", "Data Science", "Cybersecurity", "Business Administration"
    ];

    private static readonly char[] Days = ['M', 'T', 'W', 'R', 'F'];

    public static void Seed(LmsDb db, int seed)
    {
        var rng = new Random(seed);
        var now = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);

        SeedRef(db);
        SeedRoles(db);
        SeedAcademic(db, rng, now);
        SeedUsers(db, rng, now);
        SeedDelivery(db, rng, now);
        SeedContent(db, rng, now);
        SeedAssessments(db, rng, now);
        SeedAttendance(db, rng, now);
        SeedFinance(db, rng, now);
        SeedCommunication(db, rng, now);
        SeedAudit(db, rng, now);
    }

    private static void SeedRef(LmsDb db)
    {
        db.AssessmentTypeList.AddRange(
        [
            new AssessmentType { Id = 1, Code = "QUIZ", Name = "Quiz", DefaultWeightPercent = 10, SortOrder = 1, DefaultMaximumAttempts = 2 },
            new AssessmentType { Id = 2, Code = "MIDTERM", Name = "Midterm Exam", DefaultWeightPercent = 30, SortOrder = 2, DefaultMaximumAttempts = 1, IsProctored = true },
            new AssessmentType { Id = 3, Code = "FINAL", Name = "Final Exam", DefaultWeightPercent = 40, SortOrder = 3, DefaultMaximumAttempts = 1, IsProctored = true },
            new AssessmentType { Id = 4, Code = "ASSIGNMENT", Name = "Assignment", DefaultWeightPercent = 20, SortOrder = 4, DefaultMaximumAttempts = 3 },
            new AssessmentType { Id = 5, Code = "PROJECT", Name = "Project", DefaultWeightPercent = 25, SortOrder = 5, DefaultMaximumAttempts = 1 }
        ]);

        db.AttendanceStatusList.AddRange(
        [
            new AttendanceStatus { Id = 1, Code = "PRESENT", Name = "Present", CountsAsPresent = true, SortOrder = 1 },
            new AttendanceStatus { Id = 2, Code = "ABSENT", Name = "Absent", CountsAsPresent = false, SortOrder = 2, RequiresReason = true },
            new AttendanceStatus { Id = 3, Code = "LATE", Name = "Late", CountsAsPresent = true, SortOrder = 3 },
            new AttendanceStatus { Id = 4, Code = "EXCUSED", Name = "Excused", CountsAsPresent = false, SortOrder = 4, RequiresReason = true }
        ]);

        db.EnrollmentStatusList.AddRange(
        [
            new EnrollmentStatus { Id = 1, Code = "ENROLLED", Name = "Enrolled", SortOrder = 1, CountsTowardCapacity = true, AllowsAttendance = true },
            new EnrollmentStatus { Id = 2, Code = "COMPLETED", Name = "Completed", IsFinal = true, SortOrder = 2, CountsTowardCapacity = false, AllowsAttendance = false },
            new EnrollmentStatus { Id = 3, Code = "DROPPED", Name = "Dropped", IsFinal = true, SortOrder = 3 },
            new EnrollmentStatus { Id = 4, Code = "WAITLIST", Name = "Waitlisted", SortOrder = 4, CountsTowardCapacity = false },
            new EnrollmentStatus { Id = 5, Code = "FAILED", Name = "Failed", IsFinal = true, SortOrder = 5 }
        ]);

        db.PaymentMethodList.AddRange(
        [
            new PaymentMethod { Id = 1, Code = "CASH", Name = "Cash", SortOrder = 1 },
            new PaymentMethod { Id = 2, Code = "CARD", Name = "Card", RequiresReference = true, SortOrder = 2, IsOnline = true },
            new PaymentMethod { Id = 3, Code = "BANK", Name = "Bank Transfer", RequiresReference = true, SortOrder = 3 },
            new PaymentMethod { Id = 4, Code = "WALLET", Name = "E-Wallet", RequiresReference = true, SortOrder = 4, IsOnline = true }
        ]);
    }

    private static void SeedRoles(LmsDb db)
    {
        db.RoleList.AddRange(
        [
            new Role { Id = 1, Code = "admin", Name = "Administrator", IsSystem = true },
            new Role { Id = 2, Code = "instructor", Name = "Instructor", IsSystem = true },
            new Role { Id = 3, Code = "student", Name = "Student", IsSystem = true },
            new Role { Id = 4, Code = "registrar", Name = "Registrar", IsSystem = true }
        ]);
    }

    private static void SeedAcademic(LmsDb db, Random rng, DateTime now)
    {
        for (var i = 0; i < DeptCodes.Length; i++)
        {
            db.DepartmentList.Add(new Department
            {
                Id = i + 1,
                Code = DeptCodes[i],
                Name = DeptNames[i],
                Description = $"{DeptNames[i]} department",
                IsActive = true,
                CreatedAtUtc = now.AddDays(-400 + i)
            });
        }

        var programId = 1;
        foreach (var dept in db.DepartmentList)
        {
            for (var p = 1; p <= 3; p++)
            {
                db.ProgramList.Add(new AcademicProgram
                {
                    Id = programId++,
                    DepartmentId = dept.Id,
                    Code = $"{dept.Code}-P{p:00}",
                    Name = $"{dept.Name} Program {p}",
                    Description = $"Undergraduate track {p} in {dept.Name}",
                    DurationTerms = (byte)(6 + p),
                    RequiredCredits = 120 + p * 6,
                    IsActive = true
                });
            }
        }

        var courseId = 1;
        foreach (var dept in db.DepartmentList)
        {
            for (var c = 1; c <= 12; c++)
            {
                db.CourseList.Add(new Course
                {
                    Id = courseId++,
                    DepartmentId = dept.Id,
                    Code = $"{dept.Code}{100 + c}",
                    Title = $"{dept.Code} Topic {c}",
                    Description = $"Course covering topic {c} for {dept.Name}",
                    CreditHours = c % 2 == 0 ? 3 : 4,
                    PassingScore = 60,
                    IsActive = true,
                    CreatedAtUtc = now.AddDays(-300 + c)
                });
            }
        }

        long pcId = 1;
        foreach (var program in db.ProgramList)
        {
            var deptCourses = db.CourseList.Where(c => c.DepartmentId == program.DepartmentId).ToList();
            for (var i = 0; i < Math.Min(8, deptCourses.Count); i++)
            {
                db.ProgramCourseList.Add(new ProgramCourse
                {
                    Id = pcId++,
                    ProgramId = program.Id,
                    CourseId = deptCourses[i].Id,
                    RecommendedTerm = (byte)(i / 2 + 1),
                    IsRequired = i < 5
                });
            }
        }

        long prereqId = 1;
        foreach (var dept in db.DepartmentList)
        {
            var courses = db.CourseList.Where(c => c.DepartmentId == dept.Id).OrderBy(c => c.Id).ToList();
            for (var i = 1; i < courses.Count; i += 2)
            {
                db.CoursePrerequisiteList.Add(new CoursePrerequisite
                {
                    Id = prereqId++,
                    CourseId = courses[i].Id,
                    PrerequisiteCourseId = courses[i - 1].Id,
                    MinimumGradePercent = 60
                });
            }
        }
    }

    private static void SeedUsers(LmsDb db, Random rng, DateTime now)
    {
        long userId = 1;
        long studentId = 1;
        long instructorId = 1;
        long membershipId = 1;
        long userRoleId = 1;

        // Admin + registrar
        for (var i = 0; i < 5; i++)
        {
            var u = MakeUser(userId++, FirstNames[i], LastNames[i], "staff", now, rng);
            db.UserList.Add(u);
            db.UserRoleList.Add(new UserRole
            {
                Id = userRoleId++,
                UserId = u.Id,
                RoleId = i == 0 ? (short)1 : (short)4,
                AssignedAtUtc = now.AddDays(-200)
            });
        }

        // Instructors (~60)
        for (var i = 0; i < 60; i++)
        {
            var u = MakeUser(userId++, FirstNames[rng.Next(FirstNames.Length)], LastNames[rng.Next(LastNames.Length)], "inst", now, rng);
            db.UserList.Add(u);
            db.UserRoleList.Add(new UserRole
            {
                Id = userRoleId++,
                UserId = u.Id,
                RoleId = 2,
                AssignedAtUtc = now.AddDays(-180)
            });
            db.InstructorList.Add(new InstructorProfile
            {
                Id = instructorId++,
                UserId = u.Id,
                EmployeeNumber = $"E{1000 + i}",
                DepartmentId = db.DepartmentList[rng.Next(db.DepartmentList.Count)].Id,
                HireDate = DateOnly.FromDateTime(now.AddYears(-rng.Next(1, 12)).Date),
                AcademicTitle = rng.Next(2) == 0 ? "Lecturer" : "Assistant Professor",
                Biography = "Faculty member at Simulation Academy."
            });
        }

        // Students (~400)
        for (var i = 0; i < 400; i++)
        {
            var u = MakeUser(userId++, FirstNames[rng.Next(FirstNames.Length)], LastNames[rng.Next(LastNames.Length)], "stu", now, rng);
            // ensure unique email
            u.Email = $"student{i + 1:0000}@lms.local";
            db.UserList.Add(u);
            db.UserRoleList.Add(new UserRole
            {
                Id = userRoleId++,
                UserId = u.Id,
                RoleId = 3,
                AssignedAtUtc = now.AddDays(-150)
            });

            var gpa = Math.Round((decimal)(2.0 + rng.NextDouble() * 2.0), 2);
            db.StudentList.Add(new StudentProfile
            {
                Id = studentId,
                UserId = u.Id,
                StudentNumber = $"S{20240000 + i}",
                AdmissionDate = DateOnly.FromDateTime(now.AddYears(-rng.Next(0, 4)).AddDays(-rng.Next(0, 200)).Date),
                ExpectedGraduationDate = DateOnly.FromDateTime(now.AddYears(rng.Next(1, 4)).Date),
                CurrentGpa = gpa,
                EmergencyContactName = $"{LastNames[rng.Next(LastNames.Length)]} Contact",
                EmergencyContactPhone = $"+2010{rng.Next(10000000, 99999999)}"
            });

            var program = db.ProgramList[rng.Next(db.ProgramList.Count)];
            db.ProgramMembershipList.Add(new ProgramMembership
            {
                Id = membershipId++,
                StudentId = studentId,
                ProgramId = program.Id,
                JoinedAtUtc = now.AddDays(-rng.Next(30, 800)),
                IsActive = true
            });
            studentId++;
        }
    }

    private static User MakeUser(long id, string first, string last, string prefix, DateTime now, Random rng)
    {
        return new User
        {
            Id = id,
            Email = $"{prefix}.{first}.{last}.{id}@lms.local".ToLowerInvariant(),
            PasswordHash = "hash",
            FirstName = first,
            LastName = last,
            PhoneNumber = $"+2011{rng.Next(10000000, 99999999)}",
            LastLoginAtUtc = now.AddDays(-rng.Next(0, 40)),
            CreatedAtUtc = now.AddDays(-rng.Next(50, 900)),
            UpdatedAtUtc = now.AddDays(-rng.Next(0, 40)),
            Status = 1
        };
    }

    private static void SeedDelivery(LmsDb db, Random rng, DateTime now)
    {
        db.AcademicTermList.AddRange(
        [
            new AcademicTerm
            {
                Id = 1, AcademicYear = 2024, TermCode = "2024-FALL", Name = "Fall 2024",
                StartDate = new DateOnly(2024, 9, 1), EndDate = new DateOnly(2024, 12, 20),
                RegistrationStartDate = new DateOnly(2024, 8, 1), RegistrationEndDate = new DateOnly(2024, 8, 25),
                Status = 2
            },
            new AcademicTerm
            {
                Id = 2, AcademicYear = 2025, TermCode = "2025-SPRING", Name = "Spring 2025",
                StartDate = new DateOnly(2025, 2, 1), EndDate = new DateOnly(2025, 5, 30),
                RegistrationStartDate = new DateOnly(2025, 1, 5), RegistrationEndDate = new DateOnly(2025, 1, 25),
                Status = 2
            },
            new AcademicTerm
            {
                Id = 3, AcademicYear = 2025, TermCode = "2025-FALL", Name = "Fall 2025",
                StartDate = new DateOnly(2025, 9, 1), EndDate = new DateOnly(2025, 12, 20),
                RegistrationStartDate = new DateOnly(2025, 8, 1), RegistrationEndDate = new DateOnly(2025, 8, 25),
                Status = 1
            },
            new AcademicTerm
            {
                Id = 4, AcademicYear = 2026, TermCode = "2026-SPRING", Name = "Spring 2026",
                StartDate = new DateOnly(2026, 2, 1), EndDate = new DateOnly(2026, 5, 30),
                RegistrationStartDate = new DateOnly(2026, 1, 5), RegistrationEndDate = new DateOnly(2026, 1, 25),
                Status = 1
            }
        ]);

        long sectionId = 1;
        long siId = 1;
        long slotId = 1;
        var instructors = db.InstructorList.ToList();

        foreach (var term in db.AcademicTermList)
        {
            var termCourses = db.CourseList.OrderBy(_ => rng.Next()).Take(40).ToList();
            foreach (var course in termCourses)
            {
                for (var s = 1; s <= 2; s++)
                {
                    var section = new Section
                    {
                        Id = sectionId++,
                        CourseId = course.Id,
                        TermId = term.Id,
                        SectionCode = $"{course.Code}-{s:00}",
                        Capacity = (short)rng.Next(25, 45),
                        Location = $"Hall {rng.Next(1, 20)}",
                        CreatedAtUtc = now.AddDays(-60),
                        DeliveryMode = (byte)rng.Next(1, 4),
                        Status = 1
                    };
                    db.SectionList.Add(section);

                    var instructor = instructors[rng.Next(instructors.Count)];
                    db.SectionInstructorList.Add(new SectionInstructor
                    {
                        Id = siId++,
                        SectionId = section.Id,
                        InstructorId = instructor.Id,
                        IsPrimary = true,
                        AssignedAtUtc = now.AddDays(-50)
                    });

                    db.SectionMeetingSlotList.Add(new SectionMeetingSlot
                    {
                        Id = slotId++,
                        SectionId = section.Id,
                        DayCode = Days[rng.Next(Days.Length)],
                        StartTime = new TimeOnly(9 + rng.Next(0, 6), 0),
                        EndTime = new TimeOnly(11 + rng.Next(0, 5), 0)
                    });
                }
            }
        }

        long enrollmentId = 1;
        var memberships = db.ProgramMembershipList.ToDictionary(m => m.StudentId);
        foreach (var section in db.SectionList)
        {
            var take = rng.Next(15, Math.Min((int)section.Capacity, 35));
            var students = db.StudentList.OrderBy(_ => rng.Next()).Take(take).ToList();
            var pos = 0;
            foreach (var student in students)
            {
                if (!memberships.TryGetValue(student.Id, out var membership))
                    continue;

                var statusId = (byte)(rng.NextDouble() < 0.08 ? 4 : rng.NextDouble() < 0.1 ? 3 : 1);
                db.EnrollmentList.Add(new Enrollment
                {
                    Id = enrollmentId++,
                    SectionId = section.Id,
                    StudentId = student.Id,
                    EnrollmentStatusId = statusId,
                    EnrolledAtUtc = now.AddDays(-rng.Next(10, 90)),
                    CompletedAtUtc = statusId == 2 ? now.AddDays(-5) : null,
                    FinalScore = statusId is 2 or 5 ? Math.Round((decimal)(40 + rng.NextDouble() * 60), 2) : null,
                    FinalGrade = statusId is 2 or 5 ? GradeFromScore(40 + rng.NextDouble() * 60) : null,
                    ProgramMembershipId = membership.Id,
                    WaitlistPosition = statusId == 4 ? ++pos : null
                });
            }
        }
    }

    private static string GradeFromScore(double score) => score switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 60 => "D",
        _ => "F"
    };

    private static void SeedContent(LmsDb db, Random rng, DateTime now)
    {
        long moduleId = 1;
        long lessonId = 1;
        long lessonVerId = 1;
        long resourceId = 1;
        long resourceVerId = 1;
        var publisher = db.InstructorList.First().UserId;

        foreach (var course in db.CourseList)
        {
            for (var m = 1; m <= 4; m++)
            {
                var module = new CourseModule
                {
                    Id = moduleId++,
                    CourseId = course.Id,
                    Title = $"Module {m}: {course.Code}",
                    Description = $"Learning module {m}",
                    SortOrder = (short)m,
                    IsPublished = true
                };
                db.CourseModuleList.Add(module);

                for (var l = 1; l <= 3; l++)
                {
                    var lesson = new Lesson
                    {
                        Id = lessonId++,
                        ModuleId = module.Id,
                        Title = $"Lesson {m}.{l}",
                        ContentHtml = $"<p>Content for {course.Code} lesson {m}.{l}</p>",
                        EstimatedMinutes = (short)(20 + rng.Next(0, 40)),
                        SortOrder = (short)l,
                        IsPublished = true,
                        PublishedAtUtc = now.AddDays(-30)
                    };
                    db.LessonList.Add(lesson);

                    db.LessonVersionList.Add(new LessonVersion
                    {
                        Id = lessonVerId++,
                        LessonId = lesson.Id,
                        VersionNumber = 1,
                        Title = lesson.Title,
                        ContentHtml = lesson.ContentHtml,
                        EstimatedMinutes = lesson.EstimatedMinutes,
                        ChangeNote = "Initial publish",
                        PublishedAtUtc = now.AddDays(-30),
                        PublishedByUserId = publisher,
                        IsCurrent = true
                    });

                    var resource = new LearningResource
                    {
                        Id = resourceId++,
                        LessonId = lesson.Id,
                        Title = $"Slides {m}.{l}",
                        ResourceUrl = $"https://cdn.lms.local/{course.Code}/m{m}l{l}.pdf",
                        StorageKey = $"{course.Code}/m{m}/l{l}.pdf",
                        SortOrder = 1,
                        IsDownloadable = true,
                        ResourceType = 1
                    };
                    db.LearningResourceList.Add(resource);

                    db.LearningResourceVersionList.Add(new LearningResourceVersion
                    {
                        Id = resourceVerId++,
                        LearningResourceId = resource.Id,
                        VersionNumber = 1,
                        Title = resource.Title,
                        ResourceType = resource.ResourceType,
                        ResourceUrl = resource.ResourceUrl,
                        StorageKey = resource.StorageKey,
                        IsDownloadable = true,
                        ChangeNote = "v1",
                        PublishedAtUtc = now.AddDays(-30),
                        PublishedByUserId = publisher,
                        IsCurrent = true
                    });
                }
            }
        }
    }

    private static void SeedAssessments(LmsDb db, Random rng, DateTime now)
    {
        long questionId = 1;
        long choiceId = 1;
        long assessmentId = 1;
        long aqId = 1;
        long attemptId = 1;
        long answerId = 1;

        foreach (var course in db.CourseList)
        {
            var creator = db.InstructorList.First(i => i.DepartmentId == course.DepartmentId
                || true).UserId;

            for (var q = 0; q < 8; q++)
            {
                var question = new Question
                {
                    Id = questionId++,
                    CourseId = course.Id,
                    Prompt = $"[{course.Code}] Question {q + 1}: What is the correct answer?",
                    Explanation = "See lecture notes.",
                    DefaultPoints = 5,
                    IsActive = true,
                    CreatedByUserId = creator,
                    CreatedAtUtc = now.AddDays(-20),
                    QuestionType = 1
                };
                db.QuestionList.Add(question);

                for (var c = 0; c < 4; c++)
                {
                    db.QuestionChoiceList.Add(new QuestionChoice
                    {
                        Id = choiceId++,
                        QuestionId = question.Id,
                        ChoiceText = $"Option {(char)('A' + c)}",
                        IsCorrect = c == 0,
                        SortOrder = (short)(c + 1)
                    });
                }
            }
        }

        foreach (var section in db.SectionList)
        {
            var courseQuestions = db.QuestionList
                .Where(q => q.CourseId == section.CourseId)
                .Take(6)
                .ToList();
            if (courseQuestions.Count == 0)
                continue;

            var instructor = db.SectionInstructorList.First(si => si.SectionId == section.Id);
            var instUserId = db.InstructorList.First(i => i.Id == instructor.InstructorId).UserId;

            for (byte typeId = 1; typeId <= 3; typeId++)
            {
                var assessment = new Assessment
                {
                    Id = assessmentId++,
                    SectionId = section.Id,
                    AssessmentTypeId = typeId,
                    Title = $"{db.AssessmentTypeList.First(t => t.Id == typeId).Name} - {section.SectionCode}",
                    Instructions = "Answer all questions.",
                    MaximumScore = courseQuestions.Count * 5,
                    WeightPercent = db.AssessmentTypeList.First(t => t.Id == typeId).DefaultWeightPercent ?? 10,
                    MaximumAttempts = db.AssessmentTypeList.First(t => t.Id == typeId).DefaultMaximumAttempts,
                    DurationMinutes = (short)(30 * typeId),
                    AvailableFromUtc = now.AddDays(-14),
                    AvailableUntilUtc = now.AddDays(30),
                    IsPublished = true,
                    CreatedByUserId = instUserId,
                    CreatedAtUtc = now.AddDays(-14)
                };
                db.AssessmentsList.Add(assessment);

                short sort = 1;
                foreach (var q in courseQuestions)
                {
                    db.AssessmentQuestionList.Add(new AssessmentQuestion
                    {
                        Id = aqId++,
                        AssessmentId = assessment.Id,
                        QuestionId = q.Id,
                        Points = q.DefaultPoints,
                        SortOrder = sort++
                    });
                }

                var enrollments = db.EnrollmentList
                    .Where(e => e.SectionId == section.Id && e.EnrollmentStatusId == 1)
                    .Take(20)
                    .ToList();

                foreach (var enrollment in enrollments)
                {
                    if (rng.NextDouble() < 0.25)
                        continue;

                    var score = Math.Round((decimal)rng.NextDouble() * assessment.MaximumScore, 2);
                    var attempt = new AssessmentAttempt
                    {
                        Id = attemptId++,
                        AssessmentId = assessment.Id,
                        EnrollmentId = enrollment.Id,
                        AttemptNumber = 1,
                        StartedAtUtc = now.AddDays(-rng.Next(1, 10)),
                        SubmittedAtUtc = now.AddDays(-rng.Next(0, 9)),
                        GradedAtUtc = now.AddDays(-rng.Next(0, 8)),
                        Score = score,
                        GradedByUserId = instUserId,
                        Status = 3
                    };
                    db.AssessmentAttemptList.Add(attempt);

                    foreach (var aq in db.AssessmentQuestionList.Where(x => x.AssessmentId == assessment.Id))
                    {
                        var choices = db.QuestionChoiceList.Where(c => c.QuestionId == aq.QuestionId).ToList();
                        var selected = choices[rng.Next(choices.Count)];
                        db.AttemptAnswerList.Add(new AttemptAnswer
                        {
                            Id = answerId++,
                            AssessmentAttemptId = attempt.Id,
                            QuestionId = aq.QuestionId,
                            SelectedChoiceId = selected.Id,
                            AwardedPoints = selected.IsCorrect ? aq.Points : 0,
                            Feedback = selected.IsCorrect ? "Correct" : "Review material",
                            AnsweredAtUtc = attempt.StartedAtUtc.AddMinutes(rng.Next(1, 40))
                        });
                    }
                }
            }
        }
    }

    private static void SeedAttendance(LmsDb db, Random rng, DateTime now)
    {
        long sessionId = 1;
        long recordId = 1;

        foreach (var section in db.SectionList.Take(120))
        {
            var instructor = db.SectionInstructorList.First(si => si.SectionId == section.Id);
            var instUserId = db.InstructorList.First(i => i.Id == instructor.InstructorId).UserId;
            var enrollments = db.EnrollmentList
                .Where(e => e.SectionId == section.Id && e.EnrollmentStatusId == 1)
                .ToList();

            for (var week = 0; week < 6; week++)
            {
                var date = DateOnly.FromDateTime(now.AddDays(-40 + week * 7).Date);
                var session = new AttendanceSession
                {
                    Id = sessionId++,
                    SectionId = section.Id,
                    SessionDate = date,
                    StartsAtUtc = date.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc),
                    EndsAtUtc = date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc),
                    Topic = $"Week {week + 1}",
                    CreatedByUserId = instUserId,
                    CreatedAtUtc = now.AddDays(-40 + week * 7)
                };
                db.AttendanceSessionList.Add(session);

                foreach (var enrollment in enrollments)
                {
                    db.AttendanceRecordList.Add(new AttendanceRecord
                    {
                        Id = recordId++,
                        AttendanceSessionId = session.Id,
                        EnrollmentId = enrollment.Id,
                        AttendanceStatusId = (byte)rng.Next(1, 5),
                        MinutesLate = (short)(rng.NextDouble() < 0.2 ? rng.Next(5, 25) : 0),
                        RecordedByUserId = instUserId,
                        RecordedAtUtc = session.StartsAtUtc.AddMinutes(10)
                    });
                }
            }
        }
    }

    private static void SeedFinance(LmsDb db, Random rng, DateTime now)
    {
        long invoiceId = 1;
        long itemId = 1;
        long paymentId = 1;
        var adminUserId = db.UserList.First().Id;

        foreach (var student in db.StudentList)
        {
            var term = db.AcademicTermList[rng.Next(db.AcademicTermList.Count)];
            var total = 3000 + rng.Next(0, 4000);
            var paid = rng.NextDouble() < 0.7 ? total : rng.Next(0, total);

            var invoice = new Invoice
            {
                Id = invoiceId++,
                InvoiceNumber = $"INV-{term.TermCode}-{student.Id:0000}",
                StudentId = student.Id,
                TermId = term.Id,
                CurrencyCode = "EGP",
                IssuedAtUtc = now.AddDays(-rng.Next(10, 100)),
                DueAtUtc = now.AddDays(rng.Next(0, 40)),
                TotalAmount = total,
                PaidAmount = paid,
                CreatedAtUtc = now.AddDays(-rng.Next(10, 100)),
                Status = (byte)(paid >= total ? 3 : paid > 0 ? 2 : 1)
            };
            db.InvoiceList.Add(invoice);

            db.InvoiceItemList.Add(new InvoiceItem
            {
                Id = itemId++,
                InvoiceId = invoice.Id,
                Description = "Tuition",
                Quantity = 1,
                UnitPrice = total,
                LineAmount = total,
                ItemType = 1
            });

            if (paid > 0)
            {
                db.PaymentList.Add(new Payment
                {
                    Id = paymentId++,
                    InvoiceId = invoice.Id,
                    PaymentMethodId = (byte)rng.Next(1, 5),
                    Amount = paid,
                    CurrencyCode = "EGP",
                    ExternalReference = $"TX-{rng.Next(100000, 999999)}",
                    PaidAtUtc = invoice.IssuedAtUtc?.AddDays(rng.Next(1, 20)),
                    CreatedByUserId = adminUserId,
                    CreatedAtUtc = now.AddDays(-rng.Next(5, 80)),
                    Kind = 1,
                    Status = 2
                });
            }
        }
    }

    private static void SeedCommunication(LmsDb db, Random rng, DateTime now)
    {
        long id = 1;
        foreach (var section in db.SectionList.Take(100))
        {
            var instructor = db.SectionInstructorList.First(si => si.SectionId == section.Id);
            var userId = db.InstructorList.First(i => i.Id == instructor.InstructorId).UserId;
            db.AnnouncementList.Add(new Announcement
            {
                Id = id++,
                SectionId = section.Id,
                Title = $"Update for {section.SectionCode}",
                Body = "Please review this week's materials and submit your work on time.",
                PublishedAtUtc = now.AddDays(-rng.Next(1, 20)),
                ExpiresAtUtc = now.AddDays(rng.Next(10, 40)),
                CreatedByUserId = userId,
                CreatedAtUtc = now.AddDays(-rng.Next(1, 20)),
                UpdatedAtUtc = now.AddDays(-rng.Next(0, 10)),
                Status = 1
            });
        }
    }

    private static void SeedAudit(LmsDb db, Random rng, DateTime now)
    {
        long id = 1;
        var actions = new[] { "CREATE", "UPDATE", "DELETE", "LOGIN", "ENROLL", "GRADE" };
        var entities = new[] { ("identity", "Users"), ("delivery", "Enrollments"), ("assessment", "Assessments"), ("finance", "Payments") };

        for (var i = 0; i < 500; i++)
        {
            var (schema, name) = entities[rng.Next(entities.Length)];
            var actor = db.UserList[rng.Next(db.UserList.Count)];
            db.AuditLogList.Add(new AuditLog
            {
                Id = id++,
                OccurredAtUtc = now.AddMinutes(-rng.Next(0, 20000)),
                ActorUserId = actor.Id,
                ActionCode = actions[rng.Next(actions.Length)],
                EntitySchema = schema,
                EntityName = name,
                EntityKey = rng.Next(1, 5000).ToString(),
                CorrelationId = Guid.NewGuid(),
                ClientIpAddress = $"10.0.{rng.Next(0, 10)}.{rng.Next(1, 255)}"
            });
        }
    }
}
