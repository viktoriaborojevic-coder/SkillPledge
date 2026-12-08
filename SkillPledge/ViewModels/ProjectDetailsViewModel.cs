using SkillPledge.Models;

namespace SkillPledge.ViewModels;

public class ProjectDetailsViewModel
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public DateOnly? Deadline { get; init; }

    public ProjectStatus Status { get; init; }

    public DateTime CreatedAt { get; init; }

    public string OwnerName { get; init; } = string.Empty;

    public List<string> SkillsNeeded { get; init; } = [];

    public int PledgeCount { get; init; }
}
