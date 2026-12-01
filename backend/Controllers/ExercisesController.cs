using GymTracker.Api.Data;
using GymTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExercisesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ExercisesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Exercise>>> GetExercises()
    {
        var exercises = await _db.Exercises.ToListAsync();
        return Ok(exercises);
    }

    [HttpPost]
    public async Task<ActionResult<Exercise>> CreateExercise(Exercise exercise)
    {
        _db.Exercises.Add(exercise);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetExerciseById), new { id = exercise.Id }, exercise);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Exercise>> GetExerciseById(int id)
    {
        var exercise = await _db.Exercises.FindAsync(id);   // Übung mit dieser Id aus der Datenbank holen

        if (exercise is null)              // Was gilt, wenn nichts gefunden wurde?
        {
            return NotFound();       // Antwort "nicht gefunden"
        }

        return Ok(exercise);           // Antwort "ok" mit der Übung
    }
}