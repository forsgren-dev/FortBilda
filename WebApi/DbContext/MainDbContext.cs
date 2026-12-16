using Microsoft.EntityFrameworkCore;
using WebApi.DbModels;

namespace WebApi.DbContext
{
    public class MainDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public MainDbContext(DbContextOptions<MainDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = default!;
        public DbSet<Exam> Exams { get; set; } = default!;
        public DbSet<ExamAssignment> ExamAssignments { get; set; } = default!;
        public DbSet<ExamQuestion> ExamQuestions { get; set; } = default!;
        public DbSet<ExamAnswer> ExamAnswers { get; set; } = default!;
        public DbSet<ExamResult> ExamResults { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ExamAssignment>()
                .HasIndex(x => new { x.UserId, x.ExamId })
                .IsUnique();

            modelBuilder.Entity<ExamAssignment>()
                .HasOne(a => a.Exam)
                .WithMany(e => e.Assignments)
                .HasForeignKey(a => a.ExamId)
                .OnDelete(DeleteBehavior.ClientCascade);

            modelBuilder.Entity<ExamResult>()
                .HasIndex(x => x.ExamAssignmentId)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique();
        }
    }
}