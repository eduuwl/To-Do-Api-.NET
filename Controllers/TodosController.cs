using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly AppDbContext _db;
    public TodosController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoReadDto>>> Get([FromQuery] bool? isDone, [FromQuery] int? priority)
    {
        var query = _db.Todos.AsQueryable();

        if (isDone.HasValue) query = query.Where(task => task.IsDone == isDone.Value);
        if (priority.HasValue) query = query.Where(task => task.Priority == priority.Value);

        var items = await query
            .OrderBy(task => task.IsDone).ThenBy(task => task.DueDate)
            .Select(task => new TodoReadDto(task.Id, task.Title, task.IsDone, task.DueDate, task.Priority))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoReadDto>> GetById(int id)
    {
        var task = await _db.Todos.FindAsync(id);
        if (task is null) return NotFound();
        return Ok(new TodoReadDto(task.Id, task.Title, task.IsDone, task.DueDate, task.Priority));
    }

    [HttpPost]
    public async Task<ActionResult<TodoReadDto>> Create([FromBody] TodoCreateDto dto)
    {
        var task = new TodoItem
        {
            Title = dto.Title,
            DueDate = dto.DueDate,
            Priority = dto.Priority ?? 2
        };
        _db.Todos.Add(task);
        await _db.SaveChangesAsync();

        var read = new TodoReadDto(task.Id, task.Title, task.IsDone, task.DueDate, task.Priority);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, read);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoUpdateDto dto)
    {
        var task = await _db.Todos.FindAsync(id);
        if (task is null) return NotFound();

        task.Title    = dto.Title;
        task.IsDone   = dto.IsDone;
        task.DueDate  = dto.DueDate;
        task.Priority = dto.Priority ?? task.Priority;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}/done")]
    public async Task<IActionResult> MarkDone(int id)
    {
        var task = await _db.Todos.FindAsync(id);
        if (task is null) return NotFound();
        task.IsDone = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Todos.FindAsync(id);
        if (task is null) return NotFound();
        _db.Todos.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
