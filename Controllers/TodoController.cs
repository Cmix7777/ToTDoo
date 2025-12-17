using Microsoft.AspNetCore.Mvc;
using ToDOo.Models;
using ToDOo.Services;

namespace ToDOo.Controllers;

public class TodoController : Controller
{
    private readonly ITodoService _service;

    public TodoController(ITodoService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        var items = _service.GetAll();
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TodoCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _service.Create(model.Title, model.Description, model.IsCompleted);
        TempData["Success"] = "Задача создана";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var item = _service.GetById(id);
        if (item == null)
        {
            return NotFound();
        }

        var model = new TodoCreateModel
        {
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, TodoCreateModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var success = _service.Update(id, model.Title, model.Description, model.IsCompleted);
        if (!success)
        {
            return NotFound();
        }

        TempData["Success"] = "Задача обновлена";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var success = _service.Delete(id);
        if (!success)
        {
            return NotFound();
        }

        TempData["Success"] = "Задача удалена";
        return RedirectToAction("Index");
    }
}

