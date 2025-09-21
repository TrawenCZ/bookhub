using BusinessLayer.DTOs.SearchDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models;

namespace WebMVC.Controllers;

public class SearchController : Controller
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<IActionResult> GetSearchResults([FromQuery] GetSearchResultDto queryData)
    {
        if (queryData.Value.Length < 2)
        {
            return View(
                "_ErrorMessage",
                new ErrorMessageViewModel()
                {
                    Title = "Search input too short.",
                    Description =
                        "To search for a resource, you have to include at least two characters.",
                }
            );
        }
        var result = await _searchService.SearchDetailed(queryData);
        return View("_SearchResults", result);
    }
}
