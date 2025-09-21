using BusinessLayer.DTOs.SearchDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebShared.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpPost]
    public async Task<ActionResult<ResponseSearchResultDto>> SearchBasic(
        GetSearchResultDto searchData
    )
    {
        if (searchData.Value.Length < 2)
        {
            return BadRequest();
        }
        var result = await _searchService.SearchBasic(searchData);
        return Ok(result);
    }

    [HttpPost("detail")]
    public async Task<ActionResult<ResponseDetailedSearchResultDto>> SearchDetailed(
        GetSearchResultDto searchData
    )
    {
        if (searchData.Value.Length < 2)
        {
            return BadRequest();
        }
        var result = await _searchService.SearchDetailed(searchData);
        return Ok(result);
    }
}
