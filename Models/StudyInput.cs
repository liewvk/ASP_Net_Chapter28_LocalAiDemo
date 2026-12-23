using System.ComponentModel.DataAnnotations;

namespace LocalAiDemo.Models;

public class StudyInput
{
    [Required(ErrorMessage = "Enter a question.")]
    [StringLength(1000, MinimumLength = 3)]
    public string Question { get; set; } = "";
}

