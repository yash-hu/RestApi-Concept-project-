using Microsoft.EntityFrameworkCore;
using RestApi.Base;
using RestApi.Models;
namespace RestApi.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Enrollment>()
                .HasIndex(enrollment => new { enrollment.StudentId, enrollment.SubjectId })
                .IsUnique();

            modelBuilder.Entity<Subject>()
                .HasIndex(subject => subject.Name)
                .IsUnique();

            // Configure relationships
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Subject)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SubjectId);

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(user => user.UserName).UseCollation("SQL_Latin1_General_CP1_CI_AS");
                entity.HasIndex(user => user.UserName).IsUnique();
            });
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            //var username = _currentUserService.GetCurrentUsername() ?? "System";
            var username = "System";

            var entries = ChangeTracker
                .Entries<AuditableEntity>()
                .ToList();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.AddedOn = DateTime.Now;
                        entry.Entity.CreatedBy = username;
                        entry.Entity.EditedOn = DateTime.Now;
                        entry.Entity.ModifiedBy = username;
                        break;

                    case EntityState.Modified:
                        entry.Entity.EditedOn = DateTime.Now;
                        entry.Entity.ModifiedBy = username;

                        // prevent overwriting the original creation info
                        entry.Property(x => x.AddedOn).IsModified = false;
                        entry.Property(x => x.CreatedBy).IsModified = false;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
