namespace ComputahUsahs.Models;

// Only provides us a viewmodel.
public class DashboardView
{
    public ICollection<Project> Owned { get; set; } = new List<Project>();
    public ICollection<Project> Joined { get; set; } = new List<Project>();
}
