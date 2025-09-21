using AutoMapper;
using BusinessLayer.DTOs.AuthorDTOs;
using BusinessLayer.Mappers;
using BusinessLayer.Services;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using MockQueryable;
using NSubstitute;

namespace BusinessLayer.Tests.Services;

public class AuthorServiceTests
{
    private readonly IAuthorService _authorService;
    private readonly IUnitOfWork _mockUnitOfWork;

    public AuthorServiceTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile(new AuthorProfile());
        });
        var mockMapper = configuration.CreateMapper();
        _mockUnitOfWork = Substitute.For<IUnitOfWork>();
        _authorService = new AuthorService(_mockUnitOfWork, mockMapper);
    }

    [Fact]
    public async Task CreateAuthorAsync_Success()
    {
        var newAuthorDto = new AddAuthorDto() { Name = "Adler Olsen" };

        var newAuthorEntity = await _authorService.AddAuthorAsync(newAuthorDto);

        _mockUnitOfWork
            .AuthorRepository.Received(1)
            .Add(Arg.Is<Author>(ai => ai.Name == newAuthorDto.Name));

        await _mockUnitOfWork.Received(1).CommitAsync();

        Assert.NotNull(newAuthorEntity);
        Assert.Equal(newAuthorDto.Name, newAuthorEntity.Name);
    }

    [Fact]
    public async Task UpdateAuthorAsync_Success()
    {
        // Arrange
        var authorId = 1;
        var updatedNameAuthor = new UpdateAuthorDto() { Id = authorId, Name = "Patrick Rothfuss" };
        var existingAuthor = new Author() { Id = authorId, Name = "Patrik Rotfus" };

        _mockUnitOfWork.AuthorRepository.GetByIdAsync(authorId).Returns(existingAuthor);

        // Act
        var updateResult = await _authorService.UpdateAuthorAsync(updatedNameAuthor);

        // Assert
        await _mockUnitOfWork.AuthorRepository.Received(1).GetByIdAsync(authorId);
        await _mockUnitOfWork.Received(1).CommitAsync();

        Assert.Equal(updatedNameAuthor.Name, existingAuthor.Name);
        Assert.Equal(updatedNameAuthor.Id, existingAuthor.Id);

        Assert.NotNull(updateResult);
        Assert.Equal(updatedNameAuthor.Name, updateResult.Name);
    }

    [Fact]
    public async Task UpdateAuthorAsync_AuthorDoesNotExist_ReturnsNull()
    {
        // Arrange
        var authorId = 1;
        var updatedNameAuthor = new UpdateAuthorDto() { Id = authorId, Name = "Patrick Rothfuss" };

        _mockUnitOfWork.AuthorRepository.GetByIdAsync(authorId).Returns((Author?)null);

        // Act
        var updateResult = await _authorService.UpdateAuthorAsync(updatedNameAuthor);

        // Assert
        await _mockUnitOfWork.AuthorRepository.Received(1).GetByIdAsync(authorId);
        await _mockUnitOfWork.Received(0).CommitAsync();

        Assert.Null(updateResult);
    }

    [Fact]
    public async Task DeleteAuthorAsync_Success()
    {
        // Arrange
        var authorId = 1;
        var existingAuthor = new Author() { Id = authorId, Name = "Patrick Rothfuss" };

        _mockUnitOfWork.AuthorRepository.GetByIdAsync(authorId).Returns(existingAuthor);

        // Act
        var deleteResult = await _authorService.DeleteAuthorByIdAsync(authorId);

        // Assert
        await _mockUnitOfWork.AuthorRepository.Received(1).GetByIdAsync(authorId);
        _mockUnitOfWork
            .AuthorRepository.Received(1)
            .MarkAsDeleted(
                Arg.Is<Author>(ai => ai.Id == authorId && ai.Name == existingAuthor.Name)
            );
        _mockUnitOfWork.AuthorRepository.Received(0).Delete(Arg.Any<Author>());
        await _mockUnitOfWork.Received(1).CommitAsync();

        Assert.NotNull(deleteResult);
        Assert.Equal(existingAuthor.Id, deleteResult.Id);
        Assert.Equal(existingAuthor.Name, deleteResult.Name);
    }

    [Fact]
    public async Task DeleteAuthorAsync_AuthorDoesNotExist_ReturnsNull()
    {
        // Arrange
        var authorId = 1;
        _mockUnitOfWork.AuthorRepository.GetByIdAsync(authorId).Returns((Author?)null);

        // Act
        var deleteResult = await _authorService.DeleteAuthorByIdAsync(authorId);

        // Assert
        await _mockUnitOfWork.AuthorRepository.Received(1).GetByIdAsync(authorId);
        _mockUnitOfWork.AuthorRepository.Received(0).MarkAsDeleted(Arg.Any<Author>());
        _mockUnitOfWork.AuthorRepository.Received(0).Delete(Arg.Any<Author>());
        await _mockUnitOfWork.Received(0).CommitAsync();

        Assert.Null(deleteResult);
    }

    [Fact]
    public async Task GetAuthorById_Success()
    {
        // Arrange
        var authorId = 1;
        var existingAuthor = new Author() { Id = authorId, Name = "Jo Nesbø" };

        _mockUnitOfWork.AuthorRepository.GetByIdAsync(authorId).Returns(existingAuthor);

        // Act
        var getResult = await _authorService.GetAuthorByIdAsync(authorId);

        // Assert
        await _mockUnitOfWork.AuthorRepository.Received(1).GetByIdAsync(authorId);

        Assert.NotNull(getResult);
        Assert.Equal(existingAuthor.Id, getResult.Id);
        Assert.Equal(existingAuthor.Name, getResult.Name);
    }

    [Fact]
    public async Task GetAuthorById_AuthorDoesNotExist_ReturnsNull()
    {
        // Arrange
        var authorId = 1;

        _mockUnitOfWork.AuthorRepository.GetByIdAsync(authorId).Returns((Author?)null);

        // Act
        var getResult = await _authorService.GetAuthorByIdAsync(authorId);

        // Assert
        await _mockUnitOfWork.AuthorRepository.Received(1).GetByIdAsync(authorId);

        Assert.Null(getResult);
    }

    [Fact]
    public async Task GetAllAuthorsAsync_Success()
    {
        // Arrange
        var newAuthors = new List<Author>()
        {
            new() { Name = "Michael Connelly" },
            new() { Name = "John Ronald Reuel Tolkien" },
            new() { Name = "Lee Child" },
        };
        var mock = newAuthors.BuildMock();

        _mockUnitOfWork.AuthorRepository.GetQueryableAsNoTracking().Returns(mock);

        // Act
        var result = (
            await _authorService.GetAllAsync(new() { ItemsPerPage = newAuthors.Count + 5 })
        ).ToList();

        // Assert
        _mockUnitOfWork.AuthorRepository.Received(1).GetQueryableAsNoTracking();

        Assert.Equal(3, result.Count);
        Assert.Contains(result, a => newAuthors.Any(na => na.Name == a.Name));
    }

    [Fact]
    public async Task GetAllAuthorsAsync_Success_ComplexFilter()
    {
        var books = new List<Book>()
        {
            new() { Id = 1, Name = "Nine Dragons" },
            new() { Id = 2, Name = "A Wanted Man" },
            new() { Id = 3, Name = "Make Me" },
        };
        // Arrange
        var newAuthors = new List<Author>()
        {
            new() { Name = "Michael Connelly", BooksWritten = books.Slice(0, 1) },
            new()
            {
                Name = "John Ronald Reuel Tolkien",
                BooksWritten = new List<Book>()
                {
                    new() { Id = 99, Name = "The Lord of the Rings" },
                },
            },
            new() { Name = "Lee Child", BooksWritten = books.Slice(1, 2) },
        };
        var mock = newAuthors.BuildMock();

        _mockUnitOfWork.AuthorRepository.GetQueryableAsNoTracking().Returns(mock);

        // Act
        var result = (
            await _authorService.GetAllAsync(
                new()
                {
                    ItemsPerPage = newAuthors.Count + 5,
                    BookIds = books.Select(b => b.Id).ToList(),
                }
            )
        ).ToList();

        // Assert
        _mockUnitOfWork.AuthorRepository.Received(1).GetQueryableAsNoTracking();

        Assert.Equal(2, result.Count);
        Assert.Contains(
            result,
            a =>
                new List<Author>() { newAuthors.First(), newAuthors.Last() }.Any(na =>
                    na.Name == a.Name
                )
        );
    }
}
