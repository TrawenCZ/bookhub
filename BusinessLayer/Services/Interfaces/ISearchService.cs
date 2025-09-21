using BusinessLayer.DTOs.SearchDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface ISearchService
{
    public Task<ResponseSearchResultDto> SearchBasic(GetSearchResultDto searchData);
    public Task<ResponseDetailedSearchResultDto> SearchDetailed(GetSearchResultDto searchData);
}
