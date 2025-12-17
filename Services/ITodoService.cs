using ToDOo.Models;

namespace ToDOo.Services;

public interface ITodoService
{
    List<TodoItem> GetAll();
    TodoItem? GetById(int id);
    void Create(string title, string? description, bool isCompleted);
    bool Update(int id, string title, string? description, bool isCompleted);
    bool Delete(int id);
}

