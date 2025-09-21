using System.Diagnostics;
using BusinessLayer.Services.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models;
using WebMVC.Models.BookDetail;
using WebMVC.Models.Home;

namespace WebMVC.Controllers;

public class HomeController : Controller
{
    private readonly IBookService _bookService;
    private readonly IGenreService _genreService;

    public HomeController(IBookService bookService, IGenreService genreService)
    {
        _bookService = bookService;
        _genreService = genreService;
    }

    [ResponseCache(Duration = 60 * 60, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Index()
    {
        var genresToShow = (await _genreService.GetAllAsync(new() { ItemsPerPage = 8 })).ToList();
        var bookSets = new List<(string genreName, List<BookSimpleViewModel> books)>();

        for (int i = 0; i < genresToShow.Count; i += 2)
        {
            var books = (
                await _bookService.GetAllAsync(
                    new()
                    {
                        GenreIds = new() { genresToShow[i].Id, genresToShow[i + 1].Id },
                        ItemsPerPage = 12,
                    }
                )
            ).Select(b => b.Adapt<BookSimpleViewModel>()).ToList();

            bookSets.Add((genresToShow[i].Name, books));
        }

        var bestSellers = bookSets.First().books;

        return View(
            new HomeViewModel()
            {
                BestSellerBooks = new CarouselViewModel()
                {
                    Title = "Bestsellers",
                    Books = bestSellers,
                },
                OurRecommendationBook = bestSellers[new Random().Next(bestSellers.Count)],
                CarouselSets = bookSets
                    .Skip(1)
                    .Select(genreWithBooks => new CarouselViewModel()
                    {
                        Title = genreWithBooks.genreName,
                        Books = genreWithBooks.books,
                    })
                    .ToList(),
            }
        );
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book == null)
        {
            return NotFound("Book does not exist");
        }

        var bookDetailedViewModel = new BookDetailedViewModel
        {
            Name = book.Name,
            Description =
                "Contrary to popular belief, Lorem Ipsum is not simply random text. It has roots in a piece of classical Latin literature from 45 BC, making it over 2000 years old. Richard McClintock, a Latin professor at Hampden-Sydney College in Virginia, looked up one of the more obscure Latin words, consectetur, from a Lorem Ipsum passage, and going through the cites of the word in classical literature, discovered the undoubtable source.",
            Publisher = book.Publisher,
            Authors = book.Authors,
            Images = book.Images,
        };
        return View("~/Views/BookDetail/BookDetailed.cshtml", bookDetailedViewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
