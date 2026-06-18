using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;

namespace TodoApp.Controllers;

public class TodoController : Controller
{
    private static readonly List<TodoItem> _todos = new()
    {
        new TodoItem
        {
            Id = 1,
            Title = "Build your first .NET MVC todo app",
            IsDone = false,
            CreatedAt = DateTime.UtcNow
        }
    };

    public IActionResult Index()
    {
        var model = _todos.OrderBy(t => t.IsDone).ThenBy(t => t.Id).ToList();
        return View(model);
    }

    [HttpPost]
    public IActionResult Add(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            var nextId = _todos.Any() ? _todos.Max(t => t.Id) + 1 : 1;
            _todos.Add(new TodoItem
            {
                Id = nextId,
                Title = title.Trim(),
                IsDone = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Toggle(int id)
    {
        var item = _todos.FirstOrDefault(t => t.Id == id);
        if (item is not null)
        {
            item.IsDone = !item.IsDone;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var item = _todos.FirstOrDefault(t => t.Id == id);
        if (item is not null)
        {
            _todos.Remove(item);
        }

        return RedirectToAction(nameof(Index));
    }
}
