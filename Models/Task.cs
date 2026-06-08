using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models
{
    public class Task
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название задачи обязательно")]
        public string? Title { get; set; }

        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public static class TaskData
    {
        private static List<Task> _tasks = new List<Task>
        {
            new Task { Id = 1, Title = "Title01", Description = "Description01", IsCompleted = false, CreatedAt = DateTime.Now.AddDays(-2) },
            new Task { Id = 2, Title = "Title02", Description = "Description02", IsCompleted = true, CreatedAt = DateTime.Now.AddDays(-1) },
            new Task { Id = 3, Title = "Title03", Description = "Description03", IsCompleted = false, CreatedAt = DateTime.Now }
        };

        private static int _nextId = 4;

        public static List<Task> GetAll() => _tasks;

        public static Task? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

        public static void Add(Task taskInstance)
        {
            taskInstance.Id = _nextId++;
            _tasks.Add(taskInstance);
        }

        public static void Delete(int id)
        {
            var taskToDelete = GetById(id);
            if (taskToDelete != null)
            {
                _tasks.Remove(taskToDelete);
            }
        }
    }
}
