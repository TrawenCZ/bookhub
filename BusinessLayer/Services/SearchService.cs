using AutoMapper;
using BusinessLayer.DTOs;
using BusinessLayer.DTOs.AuthorDTOs;
using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.DTOs.GenreDTOs;
using BusinessLayer.DTOs.PublisherDTOs;
using BusinessLayer.DTOs.SearchDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;
using Infrastructure.Repository;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class SearchService : AbstractService, ISearchService
{
    private readonly int _resultsPerType = 8;

    public SearchService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<ResponseSearchResultDto> SearchBasic(GetSearchResultDto searchData)
    {
        var (books, genres, authors, publishers) = await SearchForValue(searchData);
        return new()
        {
            Books = MapToSearchResultList(books),
            Genres = MapToSearchResultList(genres),
            Authors = MapToSearchResultList(authors),
            Publishers = MapToSearchResultList(publishers),
        };
    }

    public async Task<ResponseDetailedSearchResultDto> SearchDetailed(GetSearchResultDto searchData)
    {
        var (books, genres, authors, publishers) = await SearchForValue(searchData, true);
        return new()
        {
            Value = searchData.Value,
            Page = searchData.Page,
            Books = books.Select(_mapper.Map<ResponseBookDto>).ToList(),
            Genres = genres.Select(_mapper.Map<ResponseGenreDto>).ToList(),
            Authors = authors.Select(_mapper.Map<ResponseAuthorDto>).ToList(),
            Publishers = publishers.Select(_mapper.Map<ResponsePublisherDto>).ToList(),
        };
    }

    private async Task<(List<Book>, List<Genre>, List<Author>, List<Publisher>)> SearchForValue(
        GetSearchResultDto searchData,
        bool pageResult = false
    )
    {
        var valueToSearch = searchData.Value;

        var books = await SearchAndLimit(
            searchData,
            pageResult,
            valueToSearch,
            _unitOfWork.BookRepository
        );

        var genres = await SearchAndLimit(
            searchData,
            pageResult,
            valueToSearch,
            _unitOfWork.GenreRepository
        );
        var authors = await SearchAndLimit(
            searchData,
            pageResult,
            valueToSearch,
            _unitOfWork.AuthorRepository
        );

        var publishers = await SearchAndLimit(
            searchData,
            pageResult,
            valueToSearch,
            _unitOfWork.PublisherRepository
        );

        return (books, genres, authors, publishers);
    }

    private Task<List<T>> SearchAndLimit<T>(
        PageableRequest pagingData,
        bool shouldPageResult,
        string valueToSearch,
        IRepository<T> repository
    )
        where T : BaseEntity, INamed
    {
        var query = repository.GetQueryableAsNoTracking().SearchInName(valueToSearch);
        return (
            shouldPageResult ? query.HandlePaging(pagingData) : query.Take(_resultsPerType)
        ).ToListAsync();
    }

    private List<SearchResultItemDto> MapToSearchResultList<T>(IEnumerable<T> entities)
        where T : INamed
    {
        return entities.Select(entity => _mapper.Map<SearchResultItemDto>(entity)).ToList();
    }
}
