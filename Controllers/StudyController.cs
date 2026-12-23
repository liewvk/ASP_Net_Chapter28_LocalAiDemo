using LocalAiDemo.Models;
using LocalAiDemo.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LocalAiDemo.Controllers;

public class StudyController : Controller
{
    private readonly OllamaService _ai;
    private readonly ILogger<StudyController> _logger;

    public StudyController(OllamaService ai,
        ILogger<StudyController> logger)
    {
        _ai = ai;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new StudyInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        StudyInput input, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(input);

        try
        {
            ViewData["Answer"] = await _ai.AskAsync(
                input.Question.Trim(), ct);
        }
        catch (OperationCanceledException)
            when (!ct.IsCancellationRequested)
        {
            ModelState.AddModelError("",
                "The model took too long. Try again.");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex,
                "Local AI HTTP request failed.");
            ModelState.AddModelError("",
                "Check Ollama and the model name.");
        }
        catch (Exception ex) when (ex is JsonException
            or KeyNotFoundException
            or InvalidOperationException)
        {
            _logger.LogWarning(ex,
                "Unexpected local AI response.");
            ModelState.AddModelError("",
                "The AI response could not be read.");
        }
        return View(input);
    }
}

