namespace GymTracker.Api.Models;

public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? MuscleGroup { get; set; }
    public string? Description { get; set; }
    public string? VideoUrl { get; set; }

    public List<WorkoutSet> Sets { get; set; } = new();
}