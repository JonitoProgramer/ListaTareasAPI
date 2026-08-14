using ListaTareasAPI.Interfaces;
using ListaTareasAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace ListaTareasAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ItaskRepository _repository;

    public TasksController(ItaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var tasks = _repository.GetAll();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var task = _repository.GetById(id);
        if (task == null) return NotFound(new { mensaje = "Tarea no encontrada" });
        return Ok(task);
    }

    [HttpPost]
    public IActionResult Create([FromBody] TaskItem task)
    {
        var createdTask = _repository.Create(task);
        return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] TaskItem task)
    {
        var updated = _repository.Update(id, task);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _repository.Delete(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}