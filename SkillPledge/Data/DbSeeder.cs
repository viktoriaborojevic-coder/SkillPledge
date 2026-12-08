using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data;

public static class DbSeeder
{
    private const string EnvironmentalStudentId = "demo-environmental-student";
    private const string BusinessStudentId = "demo-business-student";

    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync()
            || await db.Roles.AnyAsync()
            || await db.Skills.AnyAsync()
            || await db.Projects.AnyAsync()
            || await db.Pledges.AnyAsync())
        {
            return;
        }

        var users = new[]
        {
            CreateDemoUser(EnvironmentalStudentId, "demo.environmental"),
            CreateDemoUser(BusinessStudentId, "demo.business")
        };
        db.Users.AddRange(users);

        var skillNames = new[]
        {
            "Marketing",
            "Business plan",
            "Graphic design",
            "UX design",
            "Web development",
            "Mobile development",
            "Data analysis",
            "Financial planning",
            "Legal advice",
            "Social media",
            "Photography & video",
            "Copywriting"
        };
        var skills = skillNames.Select(name => new Skill { Name = name }).ToList();
        db.Skills.AddRange(skills);
        await db.SaveChangesAsync();

        var skillsByName = skills.ToDictionary(skill => skill.Name);
        var projects = new[]
        {
            new Project
            {
                Title = "Solar Study Hub",
                Description = "A student-led proposal for a solar-powered study pavilion with charging points and a small shared garden.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(75)),
                OwnerId = EnvironmentalStudentId,
                SkillsNeeded = [skillsByName["Business plan"], skillsByName["Graphic design"], skillsByName["Financial planning"]]
            },
            new Project
            {
                Title = "Campus Wayfinder",
                Description = "An accessible mobile guide that helps new students find lecture rooms, quiet spaces, and step-free routes across campus.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(60)),
                OwnerId = BusinessStudentId,
                SkillsNeeded = [skillsByName["UX design"], skillsByName["Mobile development"], skillsByName["Data analysis"]]
            },
            new Project
            {
                Title = "Neighbourhood Food Exchange",
                Description = "A community food-sharing pilot connecting student volunteers with local growers and campus societies.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(90)),
                Status = ProjectStatus.InProgress,
                OwnerId = BusinessStudentId,
                SkillsNeeded = [skillsByName["Marketing"], skillsByName["Social media"], skillsByName["Copywriting"]]
            },
            new Project
            {
                Title = "Stories of Migration Archive",
                Description = "A digital storytelling project recording the experiences and traditions of international students through interviews and photography.",
                Deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(105)),
                OwnerId = EnvironmentalStudentId,
                SkillsNeeded = [skillsByName["Photography & video"], skillsByName["Web development"], skillsByName["Legal advice"]]
            }
        };
        db.Projects.AddRange(projects);
        db.Pledges.AddRange(
            new Pledge
            {
                Project = projects[0],
                UserId = BusinessStudentId,
                Skill = skillsByName["Financial planning"],
                Hours = 8,
                Message = "I can help prepare a simple budget and funding outline."
            },
            new Pledge
            {
                Project = projects[1],
                UserId = EnvironmentalStudentId,
                Skill = skillsByName["UX design"],
                Hours = 12,
                Message = "Happy to review the route-finding flow with accessibility in mind."
            });

        await db.SaveChangesAsync();
    }

    private static IdentityUser CreateDemoUser(string id, string userName)
    {
        return new IdentityUser
        {
            Id = id,
            UserName = userName,
            NormalizedUserName = userName.ToUpperInvariant(),
            Email = $"{userName}@skillpledge.local",
            NormalizedEmail = $"{userName}@skillpledge.local".ToUpperInvariant(),
            SecurityStamp = Guid.NewGuid().ToString()
        };
    }
}
