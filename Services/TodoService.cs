using ToDOo.Models;
using ToDOo.Repositories;

namespace ToDOo.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _repo;

    public TodoService(ITodoRepository repo)
    {
        _repo = repo;
    }

    public List<TodoItem> GetAll()
    {
        return _repo.GetAll();
    }

    public TodoItem? GetById(int id)
    {
        return _repo.GetById(id);
    }

    public void Create(string title, string? description, bool isCompleted)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Заголовок обязателен");

        var item = new TodoItem
        {
            Title = title.Trim(),
            Description = description?.Trim(),
            IsCompleted = isCompleted,
            CreatedUtc = DateTime.UtcNow
        };

        _repo.Add(item);
        _repo.Save();
    }

    public bool Update(int id, string title, string? description, bool isCompleted)
    {
        var item = _repo.GetById(id);
        if (item == null) return false;
        if (string.IsNullOrWhiteSpace(title)) return false;

        item.Title = title.Trim();
        item.Description = description?.Trim();
        item.IsCompleted = isCompleted;

        _repo.Update(item);
        _repo.Save();
        return true;
    }

    public bool Delete(int id)
    {
        var item = _repo.GetById(id);
        if (item == null) return false;

        _repo.Delete(id);
        _repo.Save();
        return true;
    }
}

