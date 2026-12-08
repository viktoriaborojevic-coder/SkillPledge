using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

public class ProjectsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var projects = await db.Projects
            .AsNoTracking()
            .OrderByDescending(project => project.CreatedAt)
            .Select(project => new ProjectDetailsViewModel
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                Deadline = project.Deadline,
                Status = project.Status,
                CreatedAt = project.CreatedAt,
                OwnerName = project.Owner.UserName ?? "Student",
                SkillsNeeded = project.SkillsNeeded.Select(skill => skill.Name).ToList(),
                PledgeCount = project.Pledges.Count
            })
            .ToListAsync();

        return View(projects);
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await db.Projects
            .AsNoTracking()
            .Where(project => project.Id == id)
            .Select(project => new ProjectDetailsViewModel
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                Deadline = project.Deadline,
                Status = project.Status,
                CreatedAt = project.CreatedAt,
                OwnerName = project.Owner.UserName ?? "Student",
                SkillsNeeded = project.SkillsNeeded.Select(skill => skill.Name).ToList(),
                PledgeCount = project.Pledges.Count
            })
            .FirstOrDefaultAsync();

        return project is null ? NotFound() : View(project);
    }
}
