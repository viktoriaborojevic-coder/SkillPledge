using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Project> Projects => Set<Project>();

        public DbSet<Skill> Skills => Set<Skill>();

        public DbSet<Pledge> Pledges => Set<Pledge>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Project>(entity =>
            {
                entity.Property(project => project.Status)
                    .HasConversion<string>()
                    .HasDefaultValue(ProjectStatus.Open);
                entity.Property(project => project.Deadline)
                    .HasColumnType("date");
                entity.HasOne(project => project.Owner)
                    .WithMany()
                    .HasForeignKey(project => project.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Skill>(entity =>
            {
                entity.Property(skill => skill.Name)
                    .IsRequired()
                    .HasMaxLength(60);
                entity.HasIndex(skill => skill.Name)
                    .IsUnique();
            });

            builder.Entity<Pledge>(entity =>
            {
                entity.ToTable(table => table.HasCheckConstraint(
                    "CK_Pledges_Hours",
                    "[Hours] >= 1 AND [Hours] <= 200"));
                entity.Property(pledge => pledge.Message)
                    .HasMaxLength(500);
                entity.HasOne(pledge => pledge.Project)
                    .WithMany(project => project.Pledges)
                    .HasForeignKey(pledge => pledge.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(pledge => pledge.User)
                    .WithMany()
                    .HasForeignKey(pledge => pledge.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(pledge => pledge.Skill)
                    .WithMany()
                    .HasForeignKey(pledge => pledge.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Project>()
                .HasMany(project => project.SkillsNeeded)
                .WithMany(skill => skill.Projects)
                .UsingEntity<Dictionary<string, object>>(
                    "ProjectSkills",
                    right => right.HasOne<Skill>()
                        .WithMany()
                        .HasForeignKey("SkillId")
                        .OnDelete(DeleteBehavior.Restrict),
                    left => left.HasOne<Project>()
                        .WithMany()
                        .HasForeignKey("ProjectId")
                        .OnDelete(DeleteBehavior.Cascade),
                    join =>
                    {
                        join.ToTable("ProjectSkills");
                        join.HasKey("ProjectId", "SkillId");
                    });
        }
    }
}
