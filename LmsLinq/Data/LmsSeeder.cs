using LmsLinq.Models;

namespace LmsLinq.Data;

/// <summary>
/// Large realistic LmsTrainingLab seed (deterministic with a fixed seed).
/// Tuned for many varied LINQ quizzes: students, enrollments, assessments, attempts, finance, attendance.
/// </summary>
public static class LmsSeeder
{
    private static readonly string[] FirstNames =
    [
        "Ahmed", "Mohamed", "Mahmoud", "Omar", "Youssef", "Hassan", "Ali", "Ibrahim", "Khaled", "Mostafa",
        "Tarek", "Amr", "Karim", "Sherif", "Walid", "Bassem", "Hossam", "Ramy", "Nader", "Fady",
        "Sara", "Nour", "Mariam", "Fatma", "Aya", "Hana", "Dina", "Salma", "Yasmin", "Reem",
        "Layla", "Nada", "Heba", "Mona", "Rana", "Farida", "Menna", "Jana", "Malak", "Habiba",
        "Abdullah", "Abdelrahman", "Seif", "Ziad", "Adam", "Yasin", "Hamza", "Marwan", "Adham", "Eyad"
    ];

    private static readonly string[] LastNames =
    [
        "Hassan", "Ali", "Ibrahim", "Mahmoud", "Ahmed", "Mohamed", "Said", "Farouk", "Nabil", "Osman",
        "Gamal", "Fathy", "Saleh", "Kamel", "Rashid", "Zaki", "Mansour", "Adel", "Samir", "Hegazy",
        "Younis", "Shawky", "Abdelaziz", "Metwally", "ElSayed", "ElDin", "Soliman", "Gaber", "Radwan", "Saber",
        "Nasr", "Ashraf", "Hamdy", "Fouad", "Shehata", "Bayoumi", "Khalil", "Nassar", "Ezzat", "Lotfy"
    ];

    private static readonly string[] Cities =
    [
        "Cairo", "Giza", "Alexandria", "Mansoura", "Tanta", "Zagazig", "Assiut", "Sohag",
        "Minya", "Ismailia", "Port Said", "Suez", "Damietta", "Beni Suef", "Fayoum"
    ];

    private static readonly (string Code, string Name, string[] Courses)[] Departments =
    [
        ("CS", "Computer Science",
        [
            "Introduction to Programming", "Object-Oriented Programming", "Data Structures",
            "Algorithms Analysis", "Operating Systems", "Computer Architecture",
            "Database Systems", "Software Design Patterns", "Compilers", "Theory of Computation",
            "Parallel Computing", "Distributed Systems", "Computer Graphics", "Human-Computer Interaction",
            "Mobile Application Development", "Web Engineering"
        ]),
        ("IS", "Information Systems",
        [
            "Introduction to Information Systems", "Systems Analysis and Design", "Business Process Modeling",
            "Enterprise Systems", "Data Warehousing", "Business Intelligence",
            "IT Project Management", "Requirements Engineering", "ERP Systems", "CRM Systems",
            "Information Security Management", "Digital Transformation", "E-Commerce Systems", "IT Governance",
            "Knowledge Management", "Decision Support Systems"
        ]),
        ("SE", "Software Engineering",
        [
            "Software Engineering Fundamentals", "Agile Development", "Software Testing",
            "DevOps Practices", "Software Architecture", "Clean Code and Refactoring",
            "CI/CD Pipelines", "API Design", "Microservices", "Cloud-Native Applications",
            "Software Quality Assurance", "Secure Coding", "Product Management for Engineers", "UI Engineering",
            "Legacy Modernization", "Observability and Monitoring"
        ]),
        ("AI", "Artificial Intelligence",
        [
            "Introduction to AI", "Machine Learning", "Deep Learning",
            "Natural Language Processing", "Computer Vision", "Reinforcement Learning",
            "Neural Networks", "AI Ethics", "Prompt Engineering", "MLOps",
            "Recommender Systems", "Speech Recognition", "Generative AI", "Knowledge Graphs",
            "AI for Business", "Robotics Fundamentals"
        ]),
        ("IT", "Information Technology",
        [
            "Computer Networks", "Network Security", "Cloud Computing",
            "System Administration", "Virtualization", "Linux Administration",
            "Windows Server", "Wireless Networks", "IoT Systems", "Storage Technologies",
            "IT Service Management", "Helpdesk Operations", "Identity and Access Management", "Endpoint Security",
            "Scripting for IT", "Infrastructure as Code"
        ]),
        ("DS", "Data Science",
        [
            "Statistics for Data Science", "Python for Data Analysis", "Data Visualization",
            "SQL for Analytics", "Big Data Technologies", "Feature Engineering",
            "Time Series Analysis", "A/B Testing", "Data Mining", "ETL Pipelines",
            "Spark and Distributed Data", "Data Ethics", "Marketing Analytics", "Financial Analytics",
            "Geospatial Analytics", "Experiment Design"
        ]),
        ("CY", "Cybersecurity",
        [
            "Cybersecurity Fundamentals", "Ethical Hacking", "Cryptography",
            "Network Defense", "Web Application Security", "Malware Analysis",
            "Digital Forensics", "SOC Operations", "Threat Intelligence", "Secure Network Design",
            "Cloud Security", "Identity Security", "Incident Response", "Risk Assessment",
            "Compliance and Governance", "Penetration Testing Lab"
        ]),
        ("BA", "Business Administration",
        [
            "Principles of Management", "Financial Accounting", "Marketing Principles",
            "Organizational Behavior", "Operations Management", "Business Law",
            "Entrepreneurship", "Strategic Management", "Human Resources", "Managerial Economics",
            "Supply Chain Management", "International Business", "Consumer Behavior", "Digital Marketing",
            "Corporate Finance", "Business Analytics for Managers"
        ])
    ];

    private static readonly string[] ProgramTracks =
    [
        "Undergraduate Bachelor", "Credit-Hour Bachelor", "Professional Diploma"
    ];

    private static readonly string[] AcademicTitles =
    [
        "Teaching Assistant", "Lecturer", "Assistant Professor", "Associate Professor", "Professor"
    ];

    private static readonly string[] AnnouncementTemplates =
    [
        "Midterm schedule is posted. Please check the section board.",
        "Assignment deadline extended by 48 hours.",
        "Lab session moved to Hall B tomorrow.",
        "Guest lecture this Thursday — attendance is recommended.",
        "Quiz next week covers modules 1-3 only.",
        "Please submit project proposals before Friday 23:59.",
        "Office hours added on Sunday 12:00-14:00.",
        "Make-up session for students who missed Week 2 lab."
    ];

    private static readonly (string Prompt, string[] Choices, int CorrectIndex)[] QuestionBank =
    [
        ("Which data structure uses FIFO order?", ["Queue", "Stack", "Tree", "Graph"], 0),
        ("What does OOP stand for?", ["Object-Oriented Programming", "Open Operating Process", "Optional Output Pipeline", "Ordered Object Protocol"], 0),
        ("Which HTTP method is typically idempotent for updates?", ["PUT", "POST", "CONNECT", "TRACE"], 0),
        ("In SQL, which clause filters groups?", ["HAVING", "WHERE", "ORDER BY", "FROM"], 0),
        ("Which normal form removes transitive dependencies?", ["3NF", "1NF", "2NF", "0NF"], 0),
        ("What is the time complexity of binary search on a sorted array?", ["O(log n)", "O(n)", "O(n log n)", "O(1)"], 0),
        ("Which Git command creates a new branch?", ["git checkout -b", "git push", "git merge", "git stash"], 0),
        ("Which layer sits closest to the user in OSI?", ["Application", "Transport", "Network", "Physical"], 0),
        ("What does ACID mean in databases?", ["Atomicity Consistency Isolation Durability", "Access Control Identity Domain", "Array Cache Index Disk", "Async Compute Inbound Delivery"], 0),
        ("Which algorithm finds shortest paths with non-negative weights?", ["Dijkstra", "DFS", "Bubble Sort", "Kruskal"], 0),
        ("What is overfitting?", ["Model fits training data too closely and generalizes poorly", "Model underuses features", "Dataset is too small only", "Loss is always zero"], 0),
        ("Which activation is common in deep networks?", ["ReLU", "Bubble", "FIFO", "CRC"], 0),
        ("What does CI/CD emphasize?", ["Continuous integration and delivery", "Central inventory control", "Code indentation checks only", "Client invoice drafting"], 0),
        ("Which port is default for HTTPS?", ["443", "80", "22", "21"], 0),
        ("What is a primary key?", ["Unique identifier for a row", "Foreign table alias", "Temporary index", "Nullable duplicate column"], 0),
        ("Which test checks a single function in isolation?", ["Unit test", "Load test", "UAT", "Chaos test"], 0),
        ("What does REST typically use for resource identity?", ["URI", "Cookie only", "MAC address", "Thread id"], 0),
        ("Which structure is LIFO?", ["Stack", "Queue", "Heap set", "Ring buffer only"], 0),
        ("What is polymorphism?", ["Same interface, different implementations", "One class only", "No inheritance", "Private fields only"], 0),
        ("Which join returns matching rows from both tables?", ["INNER JOIN", "CROSS JOIN only", "FULL without match requirement", "SELF without key"], 0),
        ("What is the purpose of an index?", ["Speed up lookups", "Encrypt rows", "Delete duplicates automatically", "Replace foreign keys"], 0),
        ("Which protocol is connection-oriented?", ["TCP", "UDP", "ICMP only", "ARP only"], 0),
        ("What does MVC separate?", ["Model View Controller concerns", "Memory virtual cache", "Multi version concurrency only", "Main vendor contracts"], 0),
        ("Which metric is used for classification imbalance often?", ["F1-score", "RMSE only", "MAE only", "FPS"], 0),
        ("What is XSS?", ["Cross-site scripting", "Extra secure socket", "XML schema sync", "Xamarin style sheet"], 0),
        ("Which cloud model provides raw VMs?", ["IaaS", "SaaS", "PaaS only", "FaaS only"], 0),
        ("What does LINQ stand for?", ["Language Integrated Query", "Linear Indexed Queue", "Local In-memory Graph", "Layered Interface Notation"], 0),
        ("Which collection preserves insertion order and uniqueness in .NET?", ["HashSet does uniqueness not order; Ordered set patterns vary", "Queue only", "Stack only", "LinkedList only uniqueness"], 0),
        ("What is a foreign key?", ["Reference to another table's key", "Always unique primary", "Encrypted column", "Temporary variable"], 0),
        ("Which sorting algorithm is typically O(n log n) average?", ["Merge sort", "Bubble sort", "Bogosort", "Sleep sort"], 0)
    ];

    private static readonly string[] QuizThemes =
    [
        "Week {0} Quick Check", "Concept Drill #{0}", "Lab Checkpoint {0}",
        "Pop Quiz {0}", "Practice Set {0}", "Review Quiz {0}",
        "Module {0} Assessment", "Skill Check {0}", "Warm-up Quiz {0}",
        "Challenge Quiz {0}"
    ];

    private static readonly char[] Days = ['M', 'T', 'W', 'R', 'F', 'S'];
    private static readonly string[] Halls =
    [
        "Hall A1", "Hall A2", "Hall B1", "Hall B2", "Lab 101", "Lab 102", "Lab 201",
        "Smart Room 3", "Auditorium 1", "Seminar 4", "Studio 2", "Workshop C"
    ];

    public static void Seed(LmsDb db, int seed)
    {
        var rng = new Random(seed);
        var now = new DateTime(2026, 3, 15, 10, 0, 0, DateTimeKind.Utc);

        SeedRef(db);
        SeedRoles(db);
        SeedAcademic(db, now);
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
            new AssessmentType { Id = 1, Code = "QUIZ", Name = "Quiz", DefaultWeightPercent = 5, SortOrder = 1, DefaultMaximumAttempts = 2 },
            new AssessmentType { Id = 2, Code = "MIDTERM", Name = "Midterm Exam", DefaultWeightPercent = 25, SortOrder = 2, DefaultMaximumAttempts = 1, IsProctored = true },
            new AssessmentType { Id = 3, Code = "FINAL", Name = "Final Exam", DefaultWeightPercent = 40, SortOrder = 3, DefaultMaximumAttempts = 1, IsProctored = true },
            new AssessmentType { Id = 4, Code = "ASSIGNMENT", Name = "Assignment", DefaultWeightPercent = 15, SortOrder = 4, DefaultMaximumAttempts = 3 },
            new AssessmentType { Id = 5, Code = "PROJECT", Name = "Project", DefaultWeightPercent = 15, SortOrder = 5, DefaultMaximumAttempts = 1 },
            new AssessmentType { Id = 6, Code = "LAB", Name = "Lab Quiz", DefaultWeightPercent = 5, SortOrder = 6, DefaultMaximumAttempts = 2 },
            new AssessmentType { Id = 7, Code = "ORAL", Name = "Oral Exam", DefaultWeightPercent = 10, SortOrder = 7, DefaultMaximumAttempts = 1, IsProctored = true }
        ]);

        db.AttendanceStatusList.AddRange(
        [
            new AttendanceStatus { Id = 1, Code = "PRESENT", Name = "Present", CountsAsPresent = true, SortOrder = 1 },
            new AttendanceStatus { Id = 2, Code = "ABSENT", Name = "Absent", CountsAsPresent = false, SortOrder = 2, RequiresReason = true },
            new AttendanceStatus { Id = 3, Code = "LATE", Name = "Late", CountsAsPresent = true, SortOrder = 3 },
            new AttendanceStatus { Id = 4, Code = "EXCUSED", Name = "Excused Absence", CountsAsPresent = false, SortOrder = 4, RequiresReason = true },
            new AttendanceStatus { Id = 5, Code = "REMOTE", Name = "Remote Present", CountsAsPresent = true, SortOrder = 5 }
        ]);

        db.EnrollmentStatusList.AddRange(
        [
            new EnrollmentStatus { Id = 1, Code = "ENROLLED", Name = "Enrolled", SortOrder = 1, CountsTowardCapacity = true, AllowsAttendance = true },
            new EnrollmentStatus { Id = 2, Code = "COMPLETED", Name = "Completed", IsFinal = true, SortOrder = 2, AllowsAttendance = false },
            new EnrollmentStatus { Id = 3, Code = "DROPPED", Name = "Dropped", IsFinal = true, SortOrder = 3 },
            new EnrollmentStatus { Id = 4, Code = "WAITLIST", Name = "Waitlisted", SortOrder = 4 },
            new EnrollmentStatus { Id = 5, Code = "FAILED", Name = "Failed", IsFinal = true, SortOrder = 5 },
            new EnrollmentStatus { Id = 6, Code = "WITHDRAWN", Name = "Withdrawn", IsFinal = true, SortOrder = 6 }
        ]);

        db.PaymentMethodList.AddRange(
        [
            new PaymentMethod { Id = 1, Code = "CASH", Name = "Cash at cashier", SortOrder = 1 },
            new PaymentMethod { Id = 2, Code = "CARD", Name = "Visa/Mastercard", RequiresReference = true, SortOrder = 2, IsOnline = true },
            new PaymentMethod { Id = 3, Code = "BANK", Name = "Bank transfer (InstaPay/ACH)", RequiresReference = true, SortOrder = 3 },
            new PaymentMethod { Id = 4, Code = "WALLET", Name = "Mobile wallet (Vodafone Cash/Fawry)", RequiresReference = true, SortOrder = 4, IsOnline = true },
            new PaymentMethod { Id = 5, Code = "INSTALLMENT", Name = "Installment plan", RequiresReference = true, SortOrder = 5 }
        ]);
    }

    private static void SeedRoles(LmsDb db)
    {
        db.RoleList.AddRange(
        [
            new Role { Id = 1, Code = "admin", Name = "System Administrator", Description = "Full academic & finance access", IsSystem = true },
            new Role { Id = 2, Code = "instructor", Name = "Instructor", Description = "Teaches sections and grades assessments", IsSystem = true },
            new Role { Id = 3, Code = "student", Name = "Student", Description = "Enrolled learner", IsSystem = true },
            new Role { Id = 4, Code = "registrar", Name = "Registrar", Description = "Enrollment and records office", IsSystem = true },
            new Role { Id = 5, Code = "ta", Name = "Teaching Assistant", Description = "Supports labs and grading", IsSystem = true }
        ]);
    }

    private static void SeedAcademic(LmsDb db, DateTime now)
    {
        for (var i = 0; i < Departments.Length; i++)
        {
            var d = Departments[i];
            db.DepartmentList.Add(new Department
            {
                Id = i + 1,
                Code = d.Code,
                Name = d.Name,
                Description = $"{d.Name} department — Simulation Academy Faculty of Computing & Business.",
                IsActive = true,
                CreatedAtUtc = now.AddYears(-8).AddDays(i * 10)
            });
        }

        var programId = 1;
        foreach (var dept in db.DepartmentList)
        {
            for (var p = 0; p < ProgramTracks.Length; p++)
            {
                db.ProgramList.Add(new AcademicProgram
                {
                    Id = programId++,
                    DepartmentId = dept.Id,
                    Code = $"{dept.Code}-{(p + 1):00}",
                    Name = $"{dept.Name} — {ProgramTracks[p]}",
                    Description = $"{ProgramTracks[p]} track in {dept.Name}.",
                    DurationTerms = (byte)(p == 2 ? 4 : 8),
                    RequiredCredits = p == 2 ? 60 : 132,
                    IsActive = true
                });
            }
        }

        var courseId = 1;
        for (var di = 0; di < Departments.Length; di++)
        {
            var dept = Departments[di];
            for (var c = 0; c < dept.Courses.Length; c++)
            {
                var level = 100 + (c / 4) * 100 + (c % 4) + 1;
                db.CourseList.Add(new Course
                {
                    Id = courseId++,
                    DepartmentId = di + 1,
                    Code = $"{dept.Code}{level}",
                    Title = dept.Courses[c],
                    Description = $"Credit course: {dept.Courses[c]} ({dept.Name}). Includes lectures, labs, and continuous assessment.",
                    CreditHours = c % 3 == 0 ? 4 : 3,
                    PassingScore = 60,
                    IsActive = true,
                    CreatedAtUtc = now.AddYears(-5).AddDays(c * 3 + di)
                });
            }
        }

        long pcId = 1;
        foreach (var program in db.ProgramList)
        {
            var courses = db.CourseList.Where(c => c.DepartmentId == program.DepartmentId).OrderBy(c => c.Id).ToList();
            for (var i = 0; i < courses.Count; i++)
            {
                db.ProgramCourseList.Add(new ProgramCourse
                {
                    Id = pcId++,
                    ProgramId = program.Id,
                    CourseId = courses[i].Id,
                    RecommendedTerm = (byte)(i / 2 + 1),
                    IsRequired = i < courses.Count - 2
                });
            }
        }

        long prereqId = 1;
        foreach (var dept in db.DepartmentList)
        {
            var courses = db.CourseList.Where(c => c.DepartmentId == dept.Id).OrderBy(c => c.Id).ToList();
            for (var i = 1; i < courses.Count; i++)
            {
                if (i % 2 == 1)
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
    }

    private static void SeedUsers(LmsDb db, Random rng, DateTime now)
    {
        long userId = 1;
        long studentId = 1;
        long instructorId = 1;
        long membershipId = 1;
        long userRoleId = 1;

        void AddRole(long uid, short roleId) =>
            db.UserRoleList.Add(new UserRole
            {
                Id = userRoleId++,
                UserId = uid,
                RoleId = roleId,
                AssignedAtUtc = now.AddDays(-rng.Next(100, 900)),
                AssignedByUserId = 1
            });

        // Staff
        for (var i = 0; i < 12; i++)
        {
            var first = FirstNames[i % FirstNames.Length];
            var last = LastNames[(i * 3) % LastNames.Length];
            var u = MakeUser(userId++, first, last, now, rng, $"staff{i + 1:00}");
            db.UserList.Add(u);
            AddRole(u.Id, i < 3 ? (short)1 : (short)4);
        }

        // Instructors (~120)
        for (var i = 0; i < 120; i++)
        {
            var first = FirstNames[rng.Next(FirstNames.Length)];
            var last = LastNames[rng.Next(LastNames.Length)];
            var u = MakeUser(userId++, first, last, now, rng, $"inst{i + 1:000}");
            db.UserList.Add(u);
            AddRole(u.Id, 2);
            if (rng.NextDouble() < 0.15)
                AddRole(u.Id, 5);

            var deptId = db.DepartmentList[i % db.DepartmentList.Count].Id;
            db.InstructorList.Add(new InstructorProfile
            {
                Id = instructorId++,
                UserId = u.Id,
                EmployeeNumber = $"EMP-{2015 + (i % 10)}-{1000 + i}",
                DepartmentId = deptId,
                HireDate = DateOnly.FromDateTime(now.AddYears(-rng.Next(1, 18)).AddDays(-rng.Next(0, 300)).Date),
                AcademicTitle = AcademicTitles[Math.Min(AcademicTitles.Length - 1, i % AcademicTitles.Length)],
                Biography = $"{AcademicTitles[i % AcademicTitles.Length]} in {db.DepartmentList.First(d => d.Id == deptId).Name}. Based in {Cities[rng.Next(Cities.Length)]}."
            });
        }

        // Students (~1200) — enough variety for many LINQ quizzes
        for (var i = 0; i < 1200; i++)
        {
            var first = FirstNames[rng.Next(FirstNames.Length)];
            var last = LastNames[rng.Next(LastNames.Length)];
            var u = MakeUser(userId++, first, last, now, rng, $"stu{i + 1:0000}");
            u.Email = $"{first}.{last}.{i + 1}@student.simulation.academy".ToLowerInvariant();
            db.UserList.Add(u);
            AddRole(u.Id, 3);

            var year = 2020 + (i % 6);
            var gpa = Math.Round(1.8m + (decimal)rng.NextDouble() * 2.2m, 2);
            if (gpa > 4.0m) gpa = 4.0m;

            db.StudentList.Add(new StudentProfile
            {
                Id = studentId,
                UserId = u.Id,
                StudentNumber = $"S{year}{i + 1:00000}",
                AdmissionDate = new DateOnly(year, rng.Next(0, 2) == 0 ? 9 : 2, rng.Next(1, 28)),
                ExpectedGraduationDate = new DateOnly(year + 4, 6, 30),
                CurrentGpa = gpa,
                EmergencyContactName = $"{LastNames[rng.Next(LastNames.Length)]} {FirstNames[rng.Next(FirstNames.Length)]}",
                EmergencyContactPhone = $"+20{rng.Next(10, 13)}{rng.Next(10000000, 99999999)}"
            });

            var program = db.ProgramList[rng.Next(db.ProgramList.Count)];
            db.ProgramMembershipList.Add(new ProgramMembership
            {
                Id = membershipId++,
                StudentId = studentId,
                ProgramId = program.Id,
                JoinedAtUtc = now.AddDays(-rng.Next(30, 1400)),
                IsActive = rng.NextDouble() > 0.05
            });
            studentId++;
        }
    }

    private static User MakeUser(long id, string first, string last, DateTime now, Random rng, string localPart)
    {
        return new User
        {
            Id = id,
            Email = $"{localPart}@simulation.academy",
            PasswordHash = $"pbkdf2-sha256:{id:x}",
            FirstName = first,
            LastName = last,
            PhoneNumber = $"+2010{rng.Next(10000000, 99999999)}",
            LastLoginAtUtc = now.AddHours(-rng.Next(1, 2000)),
            CreatedAtUtc = now.AddDays(-rng.Next(60, 2000)),
            UpdatedAtUtc = now.AddDays(-rng.Next(0, 60)),
            Status = (byte)(rng.NextDouble() < 0.97 ? 1 : 2)
        };
    }

    private static void SeedDelivery(LmsDb db, Random rng, DateTime now)
    {
        db.AcademicTermList.AddRange(
        [
            Term(1, 2023, "2023-FALL", "Fall 2023", 2023, 9, 1, 2023, 12, 21, 2),
            Term(2, 2024, "2024-SPRING", "Spring 2024", 2024, 2, 3, 2024, 5, 30, 2),
            Term(3, 2024, "2024-FALL", "Fall 2024", 2024, 9, 1, 2024, 12, 20, 2),
            Term(4, 2025, "2025-SPRING", "Spring 2025", 2025, 2, 1, 2025, 5, 29, 2),
            Term(5, 2025, "2025-FALL", "Fall 2025", 2025, 9, 1, 2025, 12, 18, 1),
            Term(6, 2026, "2026-SPRING", "Spring 2026", 2026, 2, 1, 2026, 5, 28, 1)
        ]);

        long sectionId = 1;
        long siId = 1;
        long slotId = 1;

        foreach (var term in db.AcademicTermList)
        {
            foreach (var course in db.CourseList)
            {
                // More sections on current terms; lighter history on older terms.
                var sectionCount = term.Id >= 5 ? rng.Next(2, 4) : 1;
                for (var s = 1; s <= sectionCount; s++)
                {
                    var section = new Section
                    {
                        Id = sectionId++,
                        CourseId = course.Id,
                        TermId = term.Id,
                        SectionCode = $"{course.Code}-T{term.Id}-S{s}",
                        Capacity = (short)rng.Next(28, 48),
                        Location = Halls[rng.Next(Halls.Length)],
                        CreatedAtUtc = term.StartDate.ToDateTime(TimeOnly.MinValue).AddDays(-40),
                        DeliveryMode = (byte)rng.Next(1, 4),
                        Status = term.Status == 1 ? (byte)1 : (byte)2
                    };
                    db.SectionList.Add(section);

                    var pool = db.InstructorList.Where(i => i.DepartmentId == course.DepartmentId).ToList();
                    if (pool.Count == 0)
                        pool = db.InstructorList;
                    var instructor = pool[rng.Next(pool.Count)];

                    db.SectionInstructorList.Add(new SectionInstructor
                    {
                        Id = siId++,
                        SectionId = section.Id,
                        InstructorId = instructor.Id,
                        IsPrimary = true,
                        AssignedAtUtc = section.CreatedAtUtc.AddDays(2)
                    });

                    if (rng.NextDouble() < 0.35)
                    {
                        var ta = pool[rng.Next(pool.Count)];
                        if (ta.Id != instructor.Id)
                        {
                            db.SectionInstructorList.Add(new SectionInstructor
                            {
                                Id = siId++,
                                SectionId = section.Id,
                                InstructorId = ta.Id,
                                IsPrimary = false,
                                AssignedAtUtc = section.CreatedAtUtc.AddDays(3)
                            });
                        }
                    }

                    var day = Days[rng.Next(Days.Length)];
                    var startHour = 8 + rng.Next(0, 8);
                    db.SectionMeetingSlotList.Add(new SectionMeetingSlot
                    {
                        Id = slotId++,
                        SectionId = section.Id,
                        DayCode = day,
                        StartTime = new TimeOnly(startHour, rng.Next(0, 2) == 0 ? 0 : 30),
                        EndTime = new TimeOnly(startHour + 2, rng.Next(0, 2) == 0 ? 0 : 30)
                    });
                }
            }
        }

        long enrollmentId = 1;
        var membershipByStudent = db.ProgramMembershipList
            .GroupBy(m => m.StudentId)
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var section in db.SectionList)
        {
            var course = db.CourseList.First(c => c.Id == section.CourseId);
            var deptProgramIds = db.ProgramList.Where(p => p.DepartmentId == course.DepartmentId).Select(p => p.Id).ToHashSet();
            var candidates = new List<StudentProfile>(50);
            foreach (var s in db.StudentList)
            {
                if (!membershipByStudent.TryGetValue(s.Id, out var m)) continue;
                if (deptProgramIds.Contains(m.ProgramId) || rng.NextDouble() < 0.05)
                    candidates.Add(s);
            }
            // shuffle lightly
            for (var i = candidates.Count - 1; i > 0; i--)
            {
                var j = rng.Next(i + 1);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            }
            var take = rng.Next(18, Math.Min((int)section.Capacity + 5, 40));
            var candidateStudents = candidates.Take(take).ToList();

            var waitPos = 0;
            foreach (var student in candidateStudents)
            {
                if (!membershipByStudent.TryGetValue(student.Id, out var membership))
                    continue;

                byte statusId = 1;
                var roll = rng.NextDouble();
                if (roll < 0.06) statusId = 4;
                else if (roll < 0.11) statusId = 3;
                else if (roll < 0.14) statusId = 6;
                else if (section.Status == 2 && roll < 0.45) statusId = 2;
                else if (section.Status == 2 && roll < 0.52) statusId = 5;

                decimal? score = null;
                string? grade = null;
                if (statusId is 2 or 5)
                {
                    var raw = 35 + rng.NextDouble() * 65;
                    score = Math.Round((decimal)raw, 2);
                    grade = GradeFromScore(raw);
                }

                db.EnrollmentList.Add(new Enrollment
                {
                    Id = enrollmentId++,
                    SectionId = section.Id,
                    StudentId = student.Id,
                    EnrollmentStatusId = statusId,
                    EnrolledAtUtc = section.CreatedAtUtc.AddDays(rng.Next(1, 25)),
                    CompletedAtUtc = statusId is 2 or 5 ? section.CreatedAtUtc.AddDays(100) : null,
                    FinalScore = score,
                    FinalGrade = grade,
                    ProgramMembershipId = membership.Id,
                    WaitlistPosition = statusId == 4 ? ++waitPos : null
                });
            }
        }
    }

    private static AcademicTerm Term(
        int id, short year, string code, string name,
        int sy, int sm, int sd, int ey, int em, int ed, byte status) => new()
    {
        Id = id,
        AcademicYear = year,
        TermCode = code,
        Name = name,
        StartDate = new DateOnly(sy, sm, sd),
        EndDate = new DateOnly(ey, em, ed),
        RegistrationStartDate = new DateOnly(sy, sm, sd).AddDays(-30),
        RegistrationEndDate = new DateOnly(sy, sm, sd).AddDays(-5),
        Status = status
    };

    private static string GradeFromScore(double score) => score switch
    {
        >= 90 => "A",
        >= 85 => "A-",
        >= 80 => "B+",
        >= 75 => "B",
        >= 70 => "C+",
        >= 65 => "C",
        >= 60 => "D",
        _ => "F"
    };

    private static void SeedContent(LmsDb db, Random rng, DateTime now)
    {
        long moduleId = 1, lessonId = 1, lessonVerId = 1, resourceId = 1, resourceVerId = 1;
        var publisher = db.InstructorList[0].UserId;

        foreach (var course in db.CourseList)
        {
            for (var m = 1; m <= 6; m++)
            {
                var module = new CourseModule
                {
                    Id = moduleId++,
                    CourseId = course.Id,
                    Title = $"Module {m}: {course.Title} — Part {m}",
                    Description = $"Learning outcomes for {course.Code} module {m}.",
                    SortOrder = (short)m,
                    IsPublished = m <= 5 || rng.NextDouble() > 0.3
                };
                db.CourseModuleList.Add(module);

                for (var l = 1; l <= 4; l++)
                {
                    var lesson = new Lesson
                    {
                        Id = lessonId++,
                        ModuleId = module.Id,
                        Title = $"{course.Code} M{m}L{l}: Core concepts",
                        ContentHtml = $"<h2>{course.Title}</h2><p>Lesson {m}.{l} covers practical examples, exercises, and reading.</p>",
                        EstimatedMinutes = (short)(25 + rng.Next(0, 50)),
                        SortOrder = (short)l,
                        IsPublished = true,
                        PublishedAtUtc = now.AddDays(-90 + m * 7 + l)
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
                        ChangeNote = "Published for term use",
                        PublishedAtUtc = lesson.PublishedAtUtc ?? now,
                        PublishedByUserId = publisher,
                        IsCurrent = true
                    });

                    for (var r = 1; r <= 2; r++)
                    {
                        var resource = new LearningResource
                        {
                            Id = resourceId++,
                            LessonId = lesson.Id,
                            Title = r == 1 ? $"Slides — {lesson.Title}" : $"Worksheet — {lesson.Title}",
                            ResourceUrl = $"https://cdn.simulation.academy/{course.Code}/m{m}/l{l}/r{r}.pdf",
                            StorageKey = $"{course.Code}/m{m}/l{l}/r{r}.pdf",
                            SortOrder = (short)r,
                            IsDownloadable = true,
                            ResourceType = (byte)r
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
                            PublishedAtUtc = now.AddDays(-80),
                            PublishedByUserId = publisher,
                            IsCurrent = true
                        });
                    }
                }
            }
        }
    }

    private static void SeedAssessments(LmsDb db, Random rng, DateTime now)
    {
        long questionId = 1, choiceId = 1, assessmentId = 1, aqId = 1, attemptId = 1, answerId = 1;

        // Rich question bank per course (for many different quizzes)
        foreach (var course in db.CourseList)
        {
            var creator = db.InstructorList.FirstOrDefault(i => i.DepartmentId == course.DepartmentId)?.UserId
                          ?? db.InstructorList[0].UserId;

            for (var q = 0; q < 24; q++)
            {
                var bank = QuestionBank[q % QuestionBank.Length];
                var prompt = $"[{course.Code}] {bank.Prompt} (item {q + 1})";
                var question = new Question
                {
                    Id = questionId++,
                    CourseId = course.Id,
                    Prompt = prompt,
                    Explanation = "Review the related module notes and worked examples.",
                    DefaultPoints = q % 5 == 0 ? 10 : 5,
                    IsActive = true,
                    CreatedByUserId = creator,
                    CreatedAtUtc = now.AddDays(-120 + q),
                    QuestionType = (byte)(q % 7 == 0 ? 2 : 1)
                };
                db.QuestionList.Add(question);

                for (var c = 0; c < bank.Choices.Length; c++)
                {
                    db.QuestionChoiceList.Add(new QuestionChoice
                    {
                        Id = choiceId++,
                        QuestionId = question.Id,
                        ChoiceText = bank.Choices[c],
                        IsCorrect = c == bank.CorrectIndex,
                        SortOrder = (short)(c + 1)
                    });
                }
            }
        }

        var questionsByCourse = db.QuestionList.GroupBy(q => q.CourseId).ToDictionary(g => g.Key, g => g.ToList());
        var choicesByQuestion = db.QuestionChoiceList.GroupBy(c => c.QuestionId).ToDictionary(g => g.Key, g => g.ToList());
        var instructorUserByInstructorId = db.InstructorList.ToDictionary(i => i.Id, i => i.UserId);
        var primaryBySection = db.SectionInstructorList.Where(si => si.IsPrimary).ToDictionary(si => si.SectionId);
        var enrollmentsBySection = db.EnrollmentList
            .Where(e => e.EnrollmentStatusId is 1 or 2 or 5)
            .GroupBy(e => e.SectionId)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var section in db.SectionList)
        {
            if (!questionsByCourse.TryGetValue(section.CourseId, out var courseQuestions) || courseQuestions.Count == 0)
                continue;

            var primary = primaryBySection[section.Id];
            var instUserId = instructorUserByInstructorId[primary.InstructorId];
            enrollmentsBySection.TryGetValue(section.Id, out var enrollments);
            enrollments ??= [];

            // Recent terms: many varied quizzes. Older terms: lighter catalog.
            var plans = new List<(byte TypeId, string Title, int QuestionCount, short Duration)>
            {
                (2, $"Midterm — {section.SectionCode}", 10, 90),
                (3, $"Final Exam — {section.SectionCode}", 12, 120),
                (4, $"Assignment 1 — {section.SectionCode}", 5, 0),
                (5, $"Term Project — {section.SectionCode}", 4, 0)
            };

            var quizCount = section.TermId >= 5 ? 10 : 3;
            for (var qi = 1; qi <= quizCount; qi++)
            {
                var theme = QuizThemes[qi % QuizThemes.Length];
                plans.Add((1, string.Format(theme, qi) + $" ({section.SectionCode})", 5 + (qi % 4), (short)(15 + qi)));
            }

            if (section.TermId >= 5)
            {
                plans.Add((4, $"Assignment 2 — {section.SectionCode}", 5, 0));
                plans.Add((6, $"Lab Quiz A — {section.SectionCode}", 5, 25));
                plans.Add((6, $"Lab Quiz B — {section.SectionCode}", 5, 25));
                plans.Add((7, $"Oral Checkpoint — {section.SectionCode}", 4, 20));
            }

            var writeAttempts = section.TermId >= 5;

            foreach (var plan in plans)
            {
                var type = db.AssessmentTypeList.First(t => t.Id == plan.TypeId);
                var picked = courseQuestions.OrderBy(_ => rng.Next()).Take(Math.Min(plan.QuestionCount, courseQuestions.Count)).ToList();
                var maxScore = picked.Sum(q => q.DefaultPoints);

                var assessment = new Assessment
                {
                    Id = assessmentId++,
                    SectionId = section.Id,
                    AssessmentTypeId = plan.TypeId,
                    Title = plan.Title,
                    Instructions = plan.TypeId == 1
                        ? "Timed quiz. One question at a time. No external materials."
                        : "Follow department assessment policy. Academic integrity applies.",
                    MaximumScore = maxScore,
                    WeightPercent = type.DefaultWeightPercent ?? 5,
                    MaximumAttempts = type.DefaultMaximumAttempts,
                    DurationMinutes = plan.Duration == 0 ? null : plan.Duration,
                    AvailableFromUtc = now.AddDays(-60),
                    AvailableUntilUtc = now.AddDays(45),
                    IsPublished = true,
                    CreatedByUserId = instUserId,
                    CreatedAtUtc = now.AddDays(-55)
                };
                db.AssessmentsList.Add(assessment);

                short sort = 1;
                var linked = new List<AssessmentQuestion>();
                foreach (var q in picked)
                {
                    var aq = new AssessmentQuestion
                    {
                        Id = aqId++,
                        AssessmentId = assessment.Id,
                        QuestionId = q.Id,
                        Points = q.DefaultPoints,
                        SortOrder = sort++
                    };
                    linked.Add(aq);
                    db.AssessmentQuestionList.Add(aq);
                }

                if (!writeAttempts)
                    continue;

                var attemptRate = plan.TypeId == 1 ? 0.7 : plan.TypeId is 2 or 3 ? 0.65 : 0.4;
                var enrollmentSample = enrollments.OrderBy(_ => rng.Next()).Take(Math.Min(enrollments.Count, 22)).ToList();
                foreach (var enrollment in enrollmentSample)
                {
                    if (rng.NextDouble() > attemptRate)
                        continue;

                    var attempts = plan.TypeId == 1 && rng.NextDouble() < 0.2 ? 2 : 1;
                    for (byte n = 1; n <= attempts; n++)
                    {
                        var score = Math.Round((decimal)rng.NextDouble() * assessment.MaximumScore, 2);
                        var started = now.AddDays(-rng.Next(1, 50)).AddMinutes(-rng.Next(0, 300));
                        var attempt = new AssessmentAttempt
                        {
                            Id = attemptId++,
                            AssessmentId = assessment.Id,
                            EnrollmentId = enrollment.Id,
                            AttemptNumber = n,
                            StartedAtUtc = started,
                            SubmittedAtUtc = started.AddMinutes(rng.Next(8, Math.Max(9, plan.Duration == 0 ? 60 : plan.Duration))),
                            GradedAtUtc = started.AddHours(rng.Next(1, 48)),
                            Score = score,
                            GradedByUserId = instUserId,
                            Status = 3
                        };
                        db.AssessmentAttemptList.Add(attempt);

                        foreach (var aq in linked)
                        {
                            if (!choicesByQuestion.TryGetValue(aq.QuestionId, out var choices) || choices.Count == 0)
                                continue;
                            var selected = choices[rng.Next(choices.Count)];
                            db.AttemptAnswerList.Add(new AttemptAnswer
                            {
                                Id = answerId++,
                                AssessmentAttemptId = attempt.Id,
                                QuestionId = aq.QuestionId,
                                SelectedChoiceId = selected.Id,
                                AwardedPoints = selected.IsCorrect ? aq.Points : 0,
                                Feedback = selected.IsCorrect ? "Correct" : "Review the related lesson.",
                                AnsweredAtUtc = started.AddMinutes(rng.Next(1, 40))
                            });
                        }
                    }
                }
            }
        }
    }

    private static void SeedAttendance(LmsDb db, Random rng, DateTime now)
    {
        long sessionId = 1, recordId = 1;
        // Focus on current/recent sections for volume without exploding memory forever
        foreach (var section in db.SectionList.Where(s => s.TermId >= 4))
        {
            var primary = db.SectionInstructorList.First(si => si.SectionId == section.Id && si.IsPrimary);
            var userId = db.InstructorList.First(i => i.Id == primary.InstructorId).UserId;
            var enrollments = db.EnrollmentList.Where(e => e.SectionId == section.Id && e.EnrollmentStatusId == 1).ToList();
            if (enrollments.Count == 0) continue;

            for (var week = 0; week < 10; week++)
            {
                var date = DateOnly.FromDateTime(now.AddDays(-70 + week * 7).Date);
                var session = new AttendanceSession
                {
                    Id = sessionId++,
                    SectionId = section.Id,
                    SessionDate = date,
                    StartsAtUtc = date.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc),
                    EndsAtUtc = date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc),
                    Topic = $"Week {week + 1} — lecture & discussion",
                    CreatedByUserId = userId,
                    CreatedAtUtc = date.ToDateTime(new TimeOnly(12, 30), DateTimeKind.Utc)
                };
                db.AttendanceSessionList.Add(session);

                foreach (var enrollment in enrollments)
                {
                    var status = (byte)(rng.NextDouble() switch
                    {
                        < 0.72 => 1,
                        < 0.82 => 3,
                        < 0.90 => 2,
                        < 0.96 => 4,
                        _ => 5
                    });
                    db.AttendanceRecordList.Add(new AttendanceRecord
                    {
                        Id = recordId++,
                        AttendanceSessionId = session.Id,
                        EnrollmentId = enrollment.Id,
                        AttendanceStatusId = status,
                        MinutesLate = status == 3 ? (short)rng.Next(5, 35) : (short)0,
                        Notes = status == 4 ? "Medical / documented excuse" : null,
                        RecordedByUserId = userId,
                        RecordedAtUtc = session.StartsAtUtc.AddMinutes(15)
                    });
                }
            }
        }
    }

    private static void SeedFinance(LmsDb db, Random rng, DateTime now)
    {
        long invoiceId = 1, itemId = 1, paymentId = 1;
        var cashierId = db.UserList.First(u => u.Email.StartsWith("staff", StringComparison.Ordinal)).Id;

        foreach (var student in db.StudentList)
        {
            foreach (var term in db.AcademicTermList.Where(t => t.Id >= 3))
            {
                if (rng.NextDouble() < 0.25) continue;

                var tuition = 4500 + rng.Next(0, 8) * 250;
                var labFee = rng.Next(0, 3) * 150;
                var total = tuition + labFee;
                var paidRatio = rng.NextDouble();
                var paid = paidRatio < 0.15 ? 0
                    : paidRatio < 0.35 ? Math.Round(total * 0.5m, 2)
                    : total;

                var invoice = new Invoice
                {
                    Id = invoiceId++,
                    InvoiceNumber = $"INV-{term.TermCode}-{student.StudentNumber}",
                    StudentId = student.Id,
                    TermId = term.Id,
                    CurrencyCode = "EGP",
                    IssuedAtUtc = term.RegistrationStartDate.ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc),
                    DueAtUtc = term.StartDate.ToDateTime(new TimeOnly(23, 59), DateTimeKind.Utc),
                    TotalAmount = total,
                    PaidAmount = paid,
                    CreatedAtUtc = term.RegistrationStartDate.ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc),
                    Status = (byte)(paid >= total ? 3 : paid > 0 ? 2 : 1)
                };
                db.InvoiceList.Add(invoice);

                db.InvoiceItemList.Add(new InvoiceItem
                {
                    Id = itemId++,
                    InvoiceId = invoice.Id,
                    Description = $"Tuition — {term.Name}",
                    Quantity = 1,
                    UnitPrice = tuition,
                    LineAmount = tuition,
                    ItemType = 1
                });
                if (labFee > 0)
                {
                    db.InvoiceItemList.Add(new InvoiceItem
                    {
                        Id = itemId++,
                        InvoiceId = invoice.Id,
                        Description = "Lab / platform fee",
                        Quantity = 1,
                        UnitPrice = labFee,
                        LineAmount = labFee,
                        ItemType = 2
                    });
                }

                if (paid > 0)
                {
                    var chunks = paid == total && rng.NextDouble() < 0.2 ? 2 : 1;
                    var remaining = paid;
                    for (var c = 0; c < chunks; c++)
                    {
                        var amount = c == chunks - 1 ? remaining : Math.Round(paid / chunks, 2);
                        remaining -= amount;
                        db.PaymentList.Add(new Payment
                        {
                            Id = paymentId++,
                            InvoiceId = invoice.Id,
                            PaymentMethodId = (byte)rng.Next(1, db.PaymentMethodList.Count + 1),
                            Amount = amount,
                            CurrencyCode = "EGP",
                            ExternalReference = $"PAY-{term.Id}-{student.Id}-{c + 1}-{rng.Next(1000, 9999)}",
                            PaidAtUtc = invoice.IssuedAtUtc?.AddDays(rng.Next(1, 25)),
                            CreatedByUserId = cashierId,
                            CreatedAtUtc = now.AddDays(-rng.Next(5, 200)),
                            Kind = 1,
                            Status = 2
                        });
                    }
                }
            }
        }
    }

    private static void SeedCommunication(LmsDb db, Random rng, DateTime now)
    {
        long id = 1;
        foreach (var section in db.SectionList.Where(s => s.TermId >= 4))
        {
            var primary = db.SectionInstructorList.First(si => si.SectionId == section.Id && si.IsPrimary);
            var userId = db.InstructorList.First(i => i.Id == primary.InstructorId).UserId;
            var count = rng.Next(2, 6);
            for (var i = 0; i < count; i++)
            {
                db.AnnouncementList.Add(new Announcement
                {
                    Id = id++,
                    SectionId = section.Id,
                    Title = $"{section.SectionCode}: update #{i + 1}",
                    Body = AnnouncementTemplates[rng.Next(AnnouncementTemplates.Length)],
                    PublishedAtUtc = now.AddDays(-rng.Next(1, 40)),
                    ExpiresAtUtc = now.AddDays(rng.Next(7, 60)),
                    CreatedByUserId = userId,
                    CreatedAtUtc = now.AddDays(-rng.Next(1, 40)),
                    UpdatedAtUtc = now.AddDays(-rng.Next(0, 10)),
                    Status = 1
                });
            }
        }
    }

    private static void SeedAudit(LmsDb db, Random rng, DateTime now)
    {
        long id = 1;
        var actions = new[] { "CREATE", "UPDATE", "DELETE", "LOGIN", "ENROLL", "GRADE", "PAY", "PUBLISH_QUIZ", "SUBMIT_ATTEMPT" };
        var entities = new[]
        {
            ("identity", "Users"), ("delivery", "Enrollments"), ("assessment", "Assessments"),
            ("assessment", "AssessmentAttempts"), ("finance", "Payments"), ("attendance", "AttendanceRecords")
        };

        for (var i = 0; i < 2500; i++)
        {
            var (schema, name) = entities[rng.Next(entities.Length)];
            var actor = db.UserList[rng.Next(db.UserList.Count)];
            db.AuditLogList.Add(new AuditLog
            {
                Id = id++,
                OccurredAtUtc = now.AddMinutes(-rng.Next(0, 120000)),
                ActorUserId = actor.Id,
                ActionCode = actions[rng.Next(actions.Length)],
                EntitySchema = schema,
                EntityName = name,
                EntityKey = rng.Next(1, 20000).ToString(),
                CorrelationId = Guid.NewGuid(),
                ClientIpAddress = $"10.{rng.Next(0, 5)}.{rng.Next(0, 255)}.{rng.Next(1, 255)}"
            });
        }
    }
}
