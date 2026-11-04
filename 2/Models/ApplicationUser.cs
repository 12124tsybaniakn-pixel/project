using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace _2.Models;

public class ApplicationUser : IdentityUser
{
    public const string LegacyTaskOwnerId = "__studyplanner_legacy_tasks__";

    [Required, StringLength(80)]
    public string DisplayName { get; set; } = string.Empty;

    public ICollection<StudyTask> Tasks { get; set; } = new List<StudyTask>();
}