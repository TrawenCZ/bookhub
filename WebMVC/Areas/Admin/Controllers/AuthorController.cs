using BusinessLayer.DTOs.AuthorDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;

namespace WebMVC.Areas.Admin.Controllers;

public class AuthorController : AdminAbstractController
{
    private readonly IAuthorService _authorService;

    public AuthorController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Author"));
        }
        return View(author);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AddAuthorDto authorDto)
    {
        var newAuthor = await _authorService.AddAuthorAsync(authorDto);
        return View("Detail", newAuthor);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var authorToEdit = await _authorService.GetGenreByIdAsAsync<UpdateAuthorDto>(id);
        if (authorToEdit == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Author"));
        }

        return View(authorToEdit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateAuthorDto updateAuthorDto)
    {
        if (ModelState.IsValid)
        {
            var updatedAuthor = await _authorService.UpdateAuthorAsync(updateAuthorDto);
            return View("Detail", updatedAuthor);
        }

        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }
}
