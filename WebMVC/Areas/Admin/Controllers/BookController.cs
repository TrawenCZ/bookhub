using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;

namespace WebMVC.Areas.Admin.Controllers;

public class BookController : AdminAbstractController
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Book"));
        }
        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AddBookDto bookDto)
    {
        var newBook = await _bookService.AddBookAsync(bookDto);
        return View("Detail", newBook);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var bookToEdit = await _bookService.GetBookByIdAsAsync<UpdateBookDto>(id);
        if (bookToEdit == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Book"));
        }

        return View(bookToEdit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateBookDto updateBookDto)
    {
        if (ModelState.IsValid)
        {
            var updatedBook = await _bookService.UpdateBookAsync(updateBookDto);
            return View("Detail", updatedBook);
        }

        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }
}
