namespace ListaTareasAPI.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        //Le paso el ? porq puede ser null la descripcion, osea sin contenido.
        public string? Description { get; set; } 
        public bool IsCompleted { get; set; } = false;
    }
}
