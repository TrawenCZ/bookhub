using BusinessLayer.DTOs.GenreDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;

namespace WebMVC.Areas.Admin.Controllers;

public class GenreController : AdminAbstractController
{
    private readonly IGenreService _genreService;

    public GenreController(IGenreService genreService)
    {
        _genreService = genreService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var genre = await _genreService.GetGenreByIdAsync(id);
        if (genre == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Genre"));
        }
        return View(genre);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AddGenreDto genreDto)
    {
        var newGenre = await _genreService.AddGenreAsync(genreDto);
        return View("Detail", newGenre);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var genreToEdit = await _genreService.GetGenreByIdAsAsync<UpdateGenreDto>(id);
        if (genreToEdit == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Genre"));
        }

        return View(genreToEdit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateGenreDto updateGenreDto)
    {
        if (ModelState.IsValid)
        {
            var updatedGenre = await _genreService.UpdateGenreAsync(updateGenreDto);
            return View("Detail", updatedGenre);
        }

        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }
}
