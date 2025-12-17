using System.ComponentModel.DataAnnotations;

namespace ToDOo.Models;

public class TodoCreateModel
{
    [Required(ErrorMessage = "Заголовок обязателен")]
    public string Title { get; set; } = "";

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }
}

