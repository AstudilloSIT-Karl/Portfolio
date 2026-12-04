
using Microsoft.EntityFrameworkCore;
using Portfolio.Models;

namespace Portfolio.Data
{
    public class PortfolioDbContext : DbContext
    {
        public PortfolioDbContext(
            DbContextOptions<PortfolioDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectImage> ProjectImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // COURSE TABLE
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("course", "portfolio");

                entity.HasKey(c => c.CourseId);

                entity.Property(c => c.CourseId)
                    .HasColumnName("course_id");

                entity.Property(c => c.CourseCode)
                    .HasColumnName("course_code")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.HasIndex(c => c.CourseCode)
                    .IsUnique();

                entity.Property(c => c.CourseName)
                    .HasColumnName("course_name")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(c => c.Description)
                    .HasColumnName("description");
            });

            // PROJECT TABLE
            modelBuilder.Entity<Project>(entity =>
            {
                entity.ToTable("project", "portfolio");

                entity.HasKey(p => p.ProjectId);

                entity.Property(p => p.ProjectId)
                    .HasColumnName("project_id");

                entity.Property(p => p.CourseId)
                    .HasColumnName("course_id");

                entity.Property(p => p.ProjectName)
                    .HasColumnName("project_name")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(p => p.Category)
                    .HasColumnName("category")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(p => p.Period)
                    .HasColumnName("period")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(p => p.Description)
                    .HasColumnName("description");

                entity.Property(p => p.VideoUrl)
                    .HasColumnName("video_url");

                entity.HasOne(p => p.Course)
                    .WithMany(c => c.Projects)
                    .HasForeignKey(p => p.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // PROJECT IMAGE TABLE
            modelBuilder.Entity<ProjectImage>(entity =>
            {
                entity.ToTable("project_image", "portfolio");

                entity.HasKey(i => i.ImageId);

                entity.Property(i => i.ImageId)
                    .HasColumnName("image_id");

                entity.Property(i => i.ProjectId)
                    .HasColumnName("project_id");

                entity.Property(i => i.ImageUrl)
                    .HasColumnName("image_url")
                    .IsRequired();

                entity.HasOne(i => i.Project)
                    .WithMany(p => p.Images)
                    .HasForeignKey(i => i.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
