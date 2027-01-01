using System.ComponentModel.DataAnnotations;

namespace DailyTaskPlanner.Business.Settings;

public class OllamaSettings
{
    public const string SectionName = "Ollama";

    [Required]
    public string Endpoint { get; set; } = "http://localhost:11434";

    [Required]
    public string Model { get; set; } = "gemma3:4b";
}