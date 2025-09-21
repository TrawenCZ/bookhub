using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;
using WebMVC.Models;
using WebMVC.Models.BookDetail;

namespace WebMVC.Controllers;

public class BookController : Controller
{
    private readonly IBookService _bookService;
    private readonly ICartService _cartService;
    private readonly IGenreService _genreService;
    private readonly IWishlistService _wishlistService;
    private readonly UserManager<LocalIdentityUser> _userManager;

    public BookController(
        IBookService bookService,
        ICartService cartService,
        IGenreService genreService,
        IWishlistService wishlistService,
        UserManager<LocalIdentityUser> userManager
    )
    {
        _bookService = bookService;
        _cartService = cartService;
        _genreService = genreService;
        _wishlistService = wishlistService;
        _userManager = userManager;
    }

    public ActionResult Index()
    {
        return View();
    }

    [Authorize]
    [Route("Book/AddToCart/{bookId}")]
    public async Task<IActionResult> AddToCart(int bookId)
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var result = await _cartService.AddCartItemAsync(
            new() { BookId = bookId, UserId = (int)userId }
        );
        return Redirect($"/Book/Details/{bookId}?addedToCart={result != null}");
    }

    [Authorize]
    [Route("Book/AddToWishlist/{bookId}")]
    public async Task<IActionResult> AddToWishlist(int bookId)
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var successfullyAdded = true;
        try
        {
            await _wishlistService.AddWishlistItemAsync(
                new() { BookId = bookId, UserId = (int)userId }
            );
        }
        catch
        {
            successfullyAdded = false;
        }
        return Redirect($"/Book/Details/{bookId}?addedToWishlist={successfullyAdded}");
    }

    [Authorize]
    [Route("Book/RemoveFromWishlist/{bookId}")]
    public async Task<IActionResult> RemoveFromWishlist(int bookId)
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var successfullyRemoved = true;
        try
        {
            await _wishlistService.DeleteWishlistItemAsync((int)userId, bookId);
        }
        catch
        {
            successfullyRemoved = false;
        }
        return Redirect($"/Book/Details/{bookId}?removedFromWishlist={successfullyRemoved}");
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Book"));
        }

        var similarBooks = (
            await _bookService.GetAllAsync(
                new() { GenreIds = book.Genres?.Select(b => b.Id).ToList(), ItemsPerPage = 12 }
            )
        )
            .Concat(
                await _bookService.GetAllAsync(
                    new()
                    {
                        AuthorIds = book.Authors?.Select(a => a.Id).ToList(),
                        ItemsPerPage = 12,
                    }
                )
            )
            .Take(12)
            .ToList();

        var bookDetailedViewModel = book.Adapt<BookDetailedViewModel>();

        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId != null)
        {
            bookDetailedViewModel.IsWishlisted = await _wishlistService.IsWishlistedAsync(
                (int)userId,
                id
            );
        }

        bookDetailedViewModel.SimilarBooksCarousel = new CarouselViewModel()
        {
            Title = "Similar books that you might like",
            Books = similarBooks.Select(b => b.Adapt<BookSimpleViewModel>()).ToList(),
        };
        return View(bookDetailedViewModel);
    }

    public async Task<IActionResult> BooksByGenre(int id)
    {
        var genreName = (await _genreService.GetGenreByIdAsync(id))?.Name;
        if (genreName == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Genre"));
        }
        var books = await _bookService.GetAllAsync(new() { GenreIds = new() { id } });
        return View(
            "~/Views/Genre/SingleGenreBooks.cshtml",
            new GenreViewModel()
            {
                Name = genreName,
                Books = books.Select(b => b.Adapt<BookSimpleViewModel>()).ToList(),
            }
        );
    }
}
