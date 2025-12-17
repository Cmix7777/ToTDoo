using System.ComponentModel.DataAnnotations;

namespace ToDOo.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заголовок обязателен")]
    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

