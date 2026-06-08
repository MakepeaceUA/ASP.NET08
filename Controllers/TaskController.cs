using Microsoft.AspNetCore.Mvc;
using System.Text;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TaskController : Controller
    {
        public IActionResult Index(string statusFilter, string sortOrder, string searchQuery)
        {
            var filteredTasks = TaskData.GetAll();

            if (!filteredTasks.Any())
            {
                return Content("Нет задач для отображения. Создайте новую!");
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                filteredTasks = statusFilter switch
                {
                    "completed" => filteredTasks.Where(t => t.IsCompleted).ToList(),
                    "pending" => filteredTasks.Where(t => !t.IsCompleted).ToList(),
                    _ => filteredTasks
                };
            }

            filteredTasks = sortOrder switch
            {
                "desc" => filteredTasks.OrderByDescending(t => t.CreatedAt).ToList(),
                _ => filteredTasks.OrderBy(t => t.CreatedAt).ToList()
            };

            if (!string.IsNullOrEmpty(searchQuery))
            {
                filteredTasks = filteredTasks.Where(t =>
                    t.Title!.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                    (t.Description != null && t.Description.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            return View(filteredTasks);
        }

        public IActionResult Details(int id)
        {
            var selectedTask = TaskData.GetById(id);
            if (selectedTask == null)
            {
                return NotFound();
            }
            return View(selectedTask);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TodoApp.Models.Task newTask)
        {
            if (string.IsNullOrWhiteSpace(newTask.Title))
            {
                return BadRequest("Название задачи не может быть пустым.");
            }

            if (ModelState.IsValid)
            {
                newTask.CreatedAt = DateTime.Now;
                newTask.IsCompleted = false;
                TaskData.Add(newTask);
                return RedirectToAction(nameof(Index));
            }
            return View(newTask);
        }

        [HttpPost]
        public IActionResult Complete(int id)
        {
            var taskToComplete = TaskData.GetById(id);
            if (taskToComplete == null)
            {
                return NotFound();
            }
            taskToComplete.IsCompleted = true;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var taskToDelete = TaskData.GetById(id);
            if (taskToDelete == null)
            {
                return NotFound();
            }
            TaskData.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetTasksJson()
        {
            var allTasks = TaskData.GetAll();
            return Json(allTasks);
        }

        [HttpGet]
        public IActionResult DownloadTasks()
        {
            var tasksToDownload = TaskData.GetAll();
            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("ID,Title,Description,IsCompleted,CreatedAt");
            foreach (var taskItem in tasksToDownload)
            {
                csvBuilder.AppendLine($"{taskItem.Id},\"{taskItem.Title}\",\"{taskItem.Description}\",{taskItem.IsCompleted},{taskItem.CreatedAt:yyyy-MM-dd HH:mm}");
            }

            return File(Encoding.UTF8.GetBytes(csvBuilder.ToString()), "text/csv", "tasks.csv");
        }
    }
}