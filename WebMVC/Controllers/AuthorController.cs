using BusinessLayer.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models;

namespace WebMVC.Controllers;

public class AuthorController : Controller
{
    private readonly IAuthorService _authorService;
    private readonly Random _random = new();

    public AuthorController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet("random")]
    public async Task<IActionResult> RandomAuthorBooks()
    {
        var author = await _authorService.GetAuthorByIdAsync(_random.Next(1, 25));
        return View("~/Views/Author/SingleAuthorBooks.cshtml", author.Adapt<AuthorViewModel>());
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> SingleAuthorBooks(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author == null)
        {
            return NotFound("Author does not exist");
        }
        return View(author.Adapt<AuthorViewModel>());
    }
}
