using ListaTareasAPI.Data;
using ListaTareasAPI.Interfaces;
using ListaTareasAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ListaTareasAPI.Repositories
{
    public class TaskRepository : ItaskRepository
    {
        private readonly AppDbContext _context;

        // Inyectamos el AppDbContext en lugar de usar la List<TaskItem>
        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public IReadOnlyList<TaskItem> GetAll()
        {
            // Trae todas las tareas directamente de la base de datos SQLite
            return _context.Tasks.ToList();
        }

        public TaskItem? GetById(int id)
        {
            // Busca por Id en la tabla
            return _context.Tasks.FirstOrDefault(t => t.Id == id);
        }

        public TaskItem Create(TaskItem task)
        {
            // Ya no hace falta calcular el ID con el operador ternario:
            // SQLite e Entity Framework asignan el Id autoincremental automáticamente
            _context.Tasks.Add(task);
            _context.SaveChanges(); // Persiste los cambios en ListaTareas.db
            return task;
        }

        public bool Update(int id, TaskItem task)
        {
            var existingTask = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (existingTask is null) return false;

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (task is null) return false;

            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return true;
        }
    }
}