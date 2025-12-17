using Microsoft.EntityFrameworkCore;
using ToDOo.Data;
using ToDOo.Models;

namespace ToDOo.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _db;

    public TodoRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<TodoItem> GetAll()
    {
        return _db.TodoItems
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedUtc)
            .ToList();
    }

    public TodoItem? GetById(int id)
    {
        return _db.TodoItems.Find(id);
    }

    public void Add(TodoItem item)
    {
        _db.TodoItems.Add(item);
    }

    public void Update(TodoItem item)
    {
        _db.TodoItems.Update(item);
    }

    public void Delete(int id)
    {
        var found = _db.TodoItems.Find(id);
        if (found != null)
            _db.TodoItems.Remove(found);
    }

    public void Save()
    {
        _db.SaveChanges();
    }
}

