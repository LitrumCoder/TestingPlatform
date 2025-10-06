using Microsoft.EntityFrameworkCore;
using TestingPlatform.Models;
using TestingSystem.Models;
using static TestingPlatform.Enums.Enums;

namespace TestingSystem.Data
{
    public class TestingSystemContext : DbContext
    {
        public TestingSystemContext(DbContextOptions<TestingSystemContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Direction> Directions { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Attempt> Attempts { get; set; }
        public DbSet<UserAttemptAnswer> UserAttemptAnswers { get; set; }
        public DbSet<UserSelectedOption> UserSelectedOptions { get; set; }
        public DbSet<UserTextAnswer> UserTextAnswers { get; set; }
        public DbSet<TestResult> TestResults { get; set; }


        public DbSet<StudentGroup> StudentGroups { get; set; }
        public DbSet<TestStudent> TestStudents { get; set; }
        public DbSet<TestProject> TestProjects { get; set; }
        public DbSet<TestCourse> TestCourses { get; set; }
        public DbSet<TestGroup> TestGroups { get; set; }
        public DbSet<TestDirection> TestDirections { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUser(modelBuilder);
            ConfigureStudent(modelBuilder);
            ConfigureGroup(modelBuilder);
            ConfigureCourse(modelBuilder);
            ConfigureProject(modelBuilder);
            ConfigureDirection(modelBuilder);
            ConfigureTest(modelBuilder);
            ConfigureQuestion(modelBuilder);
            ConfigureAnswer(modelBuilder);
            ConfigureAttempt(modelBuilder);
            ConfigureUserAttemptAnswer(modelBuilder);
            ConfigureUserSelectedOption(modelBuilder);
            ConfigureUserTextAnswer(modelBuilder);
            ConfigureTestResult(modelBuilder);

            ConfigureJoinTables(modelBuilder);
            SeedData(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Login).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.Role).HasConversion<string>();
            });
        }

        private void ConfigureStudent(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.Property(e => e.Phone).HasMaxLength(30);

                // 1:1 with User
                entity.HasOne(s => s.User)
                      .WithOne(u => u.Student)
                      .HasForeignKey<Student>(s => s.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureGroup(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();

                // Many:1 relationships
                entity.HasOne(g => g.Direction)
                      .WithMany(d => d.Groups)
                      .HasForeignKey(g => g.DirectionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(g => g.Course)
                      .WithMany(c => c.Groups)
                      .HasForeignKey(g => g.CourseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(g => g.Project)
                      .WithMany(p => p.Groups)
                      .HasForeignKey(g => g.ProjectId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureCourse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
            });
        }

        private void ConfigureProject(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
            });
        }

        private void ConfigureDirection(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Direction>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
            });
        }

        private void ConfigureTest(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Test>(entity =>
            {
                entity.Property(e => e.IsRepeatable).HasDefaultValue(false);
                entity.Property(e => e.Type).HasConversion<string>();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsPublic).HasDefaultValue(false);
            });
        }

        private void ConfigureQuestion(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasIndex(e => new { e.TestId, e.Number }).IsUnique();
                entity.Property(e => e.IsScoring).HasDefaultValue(true);
                entity.Property(e => e.AnswerType).HasConversion<string>();

                // 1:Many with Test
                entity.HasOne(q => q.Test)
                      .WithMany(t => t.Questions)
                      .HasForeignKey(q => q.TestId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureAnswer(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Answer>(entity =>
            {
                // 1:Many with Question
                entity.HasOne(a => a.Question)
                      .WithMany(q => q.Answers)
                      .HasForeignKey(a => a.QuestionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureAttempt(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attempt>(entity =>
            {
                entity.Property(e => e.StartedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Many:1 relationships
                entity.HasOne(a => a.Test)
                      .WithMany(t => t.Attempts)
                      .HasForeignKey(a => a.TestId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Student)
                      .WithMany(s => s.Attempts)
                      .HasForeignKey(a => a.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureUserAttemptAnswer(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAttemptAnswer>(entity =>
            {
                entity.HasIndex(e => new { e.AttemptId, e.QuestionId }).IsUnique();

                // Many:1 relationships
                entity.HasOne(uaa => uaa.Attempt)
                      .WithMany(a => a.UserAttemptAnswers)
                      .HasForeignKey(uaa => uaa.AttemptId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(uaa => uaa.Question)
                      .WithMany(q => q.UserAttemptAnswers)
                      .HasForeignKey(uaa => uaa.QuestionId)
                      .OnDelete(DeleteBehavior.Restrict);

                // 1:1 with UserTextAnswer
                entity.HasOne(uaa => uaa.UserTextAnswer)
                      .WithOne(uta => uta.UserAttemptAnswer)
                      .HasForeignKey<UserTextAnswer>(uta => uta.UserAttemptAnswerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureUserSelectedOption(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserSelectedOption>(entity =>
            {
                // Many:1 relationships
                entity.HasOne(uso => uso.UserAttemptAnswer)
                      .WithMany(uaa => uaa.UserSelectedOptions)
                      .HasForeignKey(uso => uso.UserAttemptAnswerId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(uso => uso.Answer)
                      .WithMany(a => a.UserSelectedOptions)
                      .HasForeignKey(uso => uso.AnswerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureUserTextAnswer(ModelBuilder modelBuilder)
        {
            // Configuration is handled in UserAttemptAnswer
        }

        private void ConfigureTestResult(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TestResult>(entity =>
            {
                entity.HasIndex(e => new { e.TestId, e.StudentId, e.AttemptId }).IsUnique();

                // Many:1 relationships
                entity.HasOne(tr => tr.Test)
                      .WithMany(t => t.TestResults)
                      .HasForeignKey(tr => tr.TestId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(tr => tr.Attempt)
                      .WithMany(a => a.TestResults)
                      .HasForeignKey(tr => tr.AttemptId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(tr => tr.Student)
                      .WithMany(s => s.TestResults)
                      .HasForeignKey(tr => tr.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureJoinTables(ModelBuilder modelBuilder)
        {
            // StudentGroup (many:many)
            modelBuilder.Entity<StudentGroup>(entity =>
            {
                entity.HasKey(e => new { e.StudentId, e.GroupId });

                entity.HasOne(sg => sg.Student)
                      .WithMany(s => s.StudentGroups)
                      .HasForeignKey(sg => sg.StudentId);

                entity.HasOne(sg => sg.Group)
                      .WithMany(g => g.StudentGroups)
                      .HasForeignKey(sg => sg.GroupId);
            });

            // TestStudent (many:many)
            modelBuilder.Entity<TestStudent>(entity =>
            {
                entity.HasKey(e => new { e.TestId, e.StudentId });

                entity.HasOne(ts => ts.Test)
                      .WithMany(t => t.TestStudents)
                      .HasForeignKey(ts => ts.TestId);

                entity.HasOne(ts => ts.Student)
                      .WithMany(s => s.TestStudents)
                      .HasForeignKey(ts => ts.StudentId);
            });

            // TestProject (many:many)
            modelBuilder.Entity<TestProject>(entity =>
            {
                entity.HasKey(e => new { e.TestId, e.ProjectId });

                entity.HasOne(tp => tp.Test)
                      .WithMany(t => t.TestProjects)
                      .HasForeignKey(tp => tp.TestId);

                entity.HasOne(tp => tp.Project)
                      .WithMany(p => p.TestProjects)
                      .HasForeignKey(tp => tp.ProjectId);
            });

            // TestCourse (many:many)
            modelBuilder.Entity<TestCourse>(entity =>
            {
                entity.HasKey(e => new { e.TestId, e.CourseId });

                entity.HasOne(tc => tc.Test)
                      .WithMany(t => t.TestCourses)
                      .HasForeignKey(tc => tc.TestId);

                entity.HasOne(tc => tc.Course)
                      .WithMany(c => c.TestCourses)
                      .HasForeignKey(tc => tc.CourseId);
            });

            // TestGroup (many:many)
            modelBuilder.Entity<TestGroup>(entity =>
            {
                entity.HasKey(e => new { e.TestId, e.GroupId });

                entity.HasOne(tg => tg.Test)
                      .WithMany(t => t.TestGroups)
                      .HasForeignKey(tg => tg.TestId);

                entity.HasOne(tg => tg.Group)
                      .WithMany(g => g.TestGroups)
                      .HasForeignKey(tg => tg.GroupId);
            });

            // TestDirection (many:many)
            modelBuilder.Entity<TestDirection>(entity =>
            {
                entity.HasKey(e => new { e.TestId, e.DirectionId });

                entity.HasOne(td => td.Test)
                      .WithMany(t => t.TestDirections)
                      .HasForeignKey(td => td.TestId);

                entity.HasOne(td => td.Direction)
                      .WithMany(d => d.TestDirections)
                      .HasForeignKey(td => td.DirectionId);
            });
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Используем статические даты вместо DateTime.Now
            var staticDate = new DateTimeOffset(2024, 1, 15, 0, 0, 0, TimeSpan.Zero);

            // Seed Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "C# Programming" },
                new Course { Id = 2, Name = "Web Development" },
                new Course { Id = 3, Name = "Database Design" }
            );

            // Seed Projects
            modelBuilder.Entity<Project>().HasData(
                new Project { Id = 1, Name = "E-Commerce Platform" },
                new Project { Id = 2, Name = "Social Network" },
                new Project { Id = 3, Name = "Learning Management System" }
            );

            // Seed Directions
            modelBuilder.Entity<Direction>().HasData(
                new Direction { Id = 1, Name = "Software Engineering" },
                new Direction { Id = 2, Name = "Data Science" },
                new Direction { Id = 3, Name = "Web Development" }
            );

            // Seed Groups
            modelBuilder.Entity<Group>().HasData(
                new Group { Id = 1, Name = "SE-101", DirectionId = 1, CourseId = 1, ProjectId = 1 },
                new Group { Id = 2, Name = "DS-201", DirectionId = 2, CourseId = 3, ProjectId = 2 },
                new Group { Id = 3, Name = "WD-301", DirectionId = 3, CourseId = 2, ProjectId = 3 }
            );

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Login = "manager1",
                    PasswordHash = "hashed_password_1",
                    Email = "manager@test.com",
                    FirstName = "John",
                    LastName = "Smith",
                    Role = UserRole.Manager,
                    CreatedAt = staticDate  // Статическое значение
                },
                new User
                {
                    Id = 2,
                    Login = "student1",
                    PasswordHash = "hashed_password_2",
                    Email = "student1@test.com",
                    FirstName = "Alice",
                    LastName = "Johnson",
                    Role = UserRole.Student,
                    CreatedAt = staticDate  // Статическое значение
                },
                new User
                {
                    Id = 3,
                    Login = "student2",
                    PasswordHash = "hashed_password_3",
                    Email = "student2@test.com",
                    FirstName = "Bob",
                    LastName = "Brown",
                    Role = UserRole.Student,
                    CreatedAt = staticDate  // Статическое значение
                }
            );

            // Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Phone = "+1234567890", VkProfileLink = "https://vk.com/student1", UserId = 2 },
                new Student { Id = 2, Phone = "+0987654321", VkProfileLink = "https://vk.com/student2", UserId = 3 }
            );

            // Seed StudentGroups
            modelBuilder.Entity<StudentGroup>().HasData(
                new StudentGroup { StudentId = 1, GroupId = 1 },
                new StudentGroup { StudentId = 2, GroupId = 2 }
            );

            // Seed Tests - ИСПРАВЛЕННАЯ ЧАСТЬ
            modelBuilder.Entity<Test>().HasData(
                new Test
                {
                    Id = 1,
                    Title = "C# Basics Test",
                    Description = "Test basic C# programming concepts",
                    IsRepeatable = false,
                    Type = TestType.Education,
                    PublishedAt = staticDate.AddDays(-7),  // Статическое вычисление
                    Deadline = staticDate.AddDays(7),      // Статическое вычисление
                    DurationMinutes = 60,
                    IsPublic = true,
                    PassingScore = 70,
                    MaxAttempts = 3,
                    CreatedAt = staticDate  // Статическое значение
                }
            );
        
        }
    }
}