namespace GymTracker.Api.Models;

public class Workout
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? Note { get; set; }

    public List<WorkoutSet> Sets { get; set; } = new();
}