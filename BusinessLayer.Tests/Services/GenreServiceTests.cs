using AutoMapper;
using BusinessLayer.DTOs.GenreDTOs;
using BusinessLayer.Mappers;
using BusinessLayer.Services;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using MockQueryable;
using NSubstitute;

namespace BusinessLayer.Tests.Services;

public class GenreServiceTests
{
    private readonly IGenreService _genreService;
    private readonly IUnitOfWork _mockUnitOfWork;

    public GenreServiceTests()
    {
        var cfg = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile(new GenreProfile());
        });

        var mockMapper = cfg.CreateMapper();
        _mockUnitOfWork = Substitute.For<IUnitOfWork>();
        _genreService = new GenreService(_mockUnitOfWork, mockMapper);
    }

    [Fact]
    public async Task GetAllGenresAsync_ShouldReturnAllGenres()
    {
        var genres = new List<Genre>
        {
            new() { Id = 1, Name = "Romance" },
            new() { Id = 2, Name = "Science Fiction" },
            new() { Id = 3, Name = "Thriller" },
        };

        var mock = genres.BuildMock();

        _mockUnitOfWork.GenreRepository.GetQueryableAsNoTracking().Returns(mock);

        var result = (
            await _genreService.GetAllAsync(
                new GetManyGenresDto { ItemsPerPage = genres.Count + 1 }
            )
        ).ToList();

        _mockUnitOfWork.GenreRepository.Received(1).GetQueryableAsNoTracking();

        Assert.Equal(genres.Count, result.Count);

        Assert.Contains(result, genre => genres.Any(g => g.Name == genre.Name));
    }

    [Fact]
    public async Task GetAllGenresAsync_EmptyGenres_ShouldReturnEmptyList()
    {
        var genres = new List<Genre>();

        var mock = genres.BuildMock();

        _mockUnitOfWork.GenreRepository.GetQueryableAsNoTracking().Returns(mock);

        var result = (
            await _genreService.GetAllAsync(new GetManyGenresDto { ItemsPerPage = 5 })
        ).ToList();

        _mockUnitOfWork.GenreRepository.Received(1).GetQueryableAsNoTracking();

        Assert.Equal(genres.Count, result.Count);

        Assert.Empty(result);
    }

    [Fact]
    public async Task AddGenreAsync_ShouldAddGenre()
    {
        var genreDto = new AddGenreDto { Name = "Terror" };

        var genreEntity = await _genreService.AddGenreAsync(genreDto);

        _mockUnitOfWork
            .GenreRepository.Received(1)
            .Add(Arg.Is<Genre>(g => g.Name == genreDto.Name));

        await _mockUnitOfWork.Received(1).CommitAsync();

        Assert.NotNull(genreEntity);
        Assert.Equal(genreDto.Name, genreEntity.Name);
    }

    [Fact]
    public async Task UpdateGenreAsync_ShouldUpdateGenre()
    {
        var genreId = 1;
        var updatedGenre = new UpdateGenreDto { Id = genreId, Name = "Garbage" };
        var oldGenre = new Genre { Id = genreId, Name = "Manga" };

        _mockUnitOfWork.GenreRepository.GetByIdAsync(genreId).Returns(oldGenre);

        var updateResult = await _genreService.UpdateGenreAsync(updatedGenre);

        await _mockUnitOfWork.GenreRepository.Received(1).GetByIdAsync(genreId);
        await _mockUnitOfWork.Received(1).CommitAsync();

        Assert.Equal(updatedGenre.Id, oldGenre.Id);
        Assert.Equal(updatedGenre.Name, oldGenre.Name);

        Assert.NotNull(updateResult);
        Assert.Equal(updatedGenre.Name, updateResult.Name);
    }

    [Fact]
    public async Task GetGenreByIdAsync_ShouldReturnGenre()
    {
        var genreId = 1;
        var genreEntity = new Genre { Id = genreId, Name = "Comics" };

        _mockUnitOfWork.GenreRepository.GetByIdAsync(genreId).Returns(genreEntity);

        var getResult = await _genreService.GetGenreByIdAsync(genreId);

        await _mockUnitOfWork.GenreRepository.Received(1).GetByIdAsync(genreId);

        Assert.NotNull(getResult);
        Assert.Equal(genreEntity.Id, getResult.Id);
        Assert.Equal(genreEntity.Name, getResult.Name);
    }

    [Fact]
    public async Task GetGenreByIdAsync_GenreDoesNotExist_ShouldReturnNull()
    {
        var genreId = 1;

        _mockUnitOfWork.GenreRepository.GetByIdAsync(genreId).Returns((Genre?)null);

        var getResult = await _genreService.GetGenreByIdAsync(genreId);

        await _mockUnitOfWork.GenreRepository.Received(1).GetByIdAsync(genreId);

        Assert.Null(getResult);
    }

    [Fact]
    public async Task DeleteGenreByIdAsync_ShouldDeleteGenre()
    {
        var genreId = 1;

        var genreEntity = new Genre { Id = genreId, Name = "Comics" };

        _mockUnitOfWork.GenreRepository.GetByIdAsync(genreId).Returns(genreEntity);

        var deleteResult = await _genreService.DeleteGenreByIdAsync(genreId);

        await _mockUnitOfWork.GenreRepository.Received(1).GetByIdAsync(genreId);

        _mockUnitOfWork
            .GenreRepository.Received(1)
            .MarkAsDeleted(Arg.Is<Genre>(g => g.Id == genreId && g.Name == genreEntity.Name));

        _mockUnitOfWork.GenreRepository.Received(0).Delete(Arg.Any<Genre>());
        await _mockUnitOfWork.Received(1).CommitAsync();

        Assert.NotNull(deleteResult);
        Assert.Equal(genreEntity.Id, deleteResult.Id);
        Assert.Equal(genreEntity.Name, deleteResult.Name);
    }

    [Fact]
    public async Task DeleteGenreByIdAsync_GenreDoesNotExist_ShouldReturnNull()
    {
        var genreId = 1;
        _mockUnitOfWork.GenreRepository.GetByIdAsync(genreId).Returns((Genre?)null);

        var deleteResult = await _genreService.DeleteGenreByIdAsync(genreId);

        await _mockUnitOfWork.GenreRepository.Received(1).GetByIdAsync(genreId);
        _mockUnitOfWork.GenreRepository.Received(0).MarkAsDeleted(Arg.Any<Genre>());
        _mockUnitOfWork.GenreRepository.Received(0).Delete(Arg.Any<Genre>());
        await _mockUnitOfWork.Received(0).CommitAsync();

        Assert.Null(deleteResult);
    }
}
