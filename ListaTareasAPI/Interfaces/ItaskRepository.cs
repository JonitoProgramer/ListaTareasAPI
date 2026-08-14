using ListaTareasAPI.Models;

namespace ListaTareasAPI.Interfaces
{
    public interface ItaskRepository
    {
        IReadOnlyList<TaskItem> GetAll();
        TaskItem? GetById (int id);
        TaskItem Create(TaskItem task);
        bool Update(int id, TaskItem task);
        bool Delete(int id);
    }
}
