using AutoMapper;
using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.Mappers;
using BusinessLayer.Services;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using MockQueryable;
using NSubstitute;

namespace BusinessLayer.Tests.Services;

public class BookServiceTests
{
    private readonly IBookService _bookService;
    private readonly IUnitOfWork _mockUnitOfWork;

    private readonly List<Book> _books;
    private readonly Dictionary<string, Genre> _genreDict;

    public BookServiceTests()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile(new BookProfile());
        });
        var mockMapper = configuration.CreateMapper();
        _mockUnitOfWork = Substitute.For<IUnitOfWork>();
        _bookService = new BookService(_mockUnitOfWork, mockMapper);

        _genreDict = CreateMockedGenreDictionary();
        _books = GetMockedBooks();

        var mock = _books.BuildMock();
        _mockUnitOfWork.BookRepository.GetQueryableAsNoTracking().Returns(mock);
    }

    [Fact]
    public async Task CreateBookAsync_ShouldSuccess()
    {
        // Arrange
        var newBookDto = new AddBookDto()
        {
            Isbn = "978-1-56619-909-4",
            Name = "The Lord of the Rings",
            Price = 490,
        };

        // Act
        var result = await _bookService.AddBookAsync(newBookDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(newBookDto.Name, result.Name);
        Assert.Equal(newBookDto.Price, result.Price);
    }

    [Fact]
    public async Task GetBookByIdAsync_ShouldSuccess()
    {
        // Arrange
        var bookId = 1;
        var book = new Book
        {
            Id = bookId,
            Isbn = "978-1-56619-909-4",
            Name = "The Lord of the Rings",
            Price = 490,
        };
        _mockUnitOfWork.BookRepository.GetByIdAsync(bookId).Returns(book);

        // Act
        var result = await _bookService.GetBookByIdAsync(bookId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(book.Name, result.Name);
        Assert.Equal(book.Price, result.Price);
    }

    [Fact]
    public async Task UpdateBookAsync_ShouldSuccess()
    {
        // Arrange
        var bookId = 1;
        var book = new Book()
        {
            Id = bookId,
            Isbn = "978-1-56619-909-4",
            Name = "The Lord of the Rings",
            Price = 490,
        };
        var updateBookDto = new UpdateBookDto()
        {
            Id = bookId,
            Name = "The Hobbit",
            Price = 300,
        };
        _mockUnitOfWork.BookRepository.GetByIdAsync(bookId).Returns(book);

        // Act
        var result = await _bookService.UpdateBookAsync(updateBookDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updateBookDto.Name, result.Name);
        Assert.Equal(updateBookDto.Price, result.Price);
    }

    [Fact]
    public async Task DeleteBookByIdAsync_ShouldSuccess()
    {
        // Arrange
        var book = _books.First();
        var bookId = book.Id;
        _mockUnitOfWork.BookRepository.GetByIdAsync(bookId).Returns(book);

        // Act
        var result = await _bookService.DeleteBookByIdAsync(bookId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(book.Name, result.Name);
        Assert.Equal(book.Price, result.Price);
    }

    [Fact]
    public async Task BookExistsByIdAsync_ShouldSuccess()
    {
        // Arrange
        var bookId = 1;
        _mockUnitOfWork.BookRepository.ExistsByIdAsync(bookId).Returns(true);

        // Act
        var result = await _bookService.BookExistsByIdAsync(bookId);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldSuccess()
    {
        var getManyBooksDto = new GetManyBooksDto();

        // Act
        var result = await _bookService.GetAllAsync(getManyBooksDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(_books.Count, result.Count());
    }

    [Fact]
    public async Task GetAllAsync_WithPriceFilter_ShouldSuccess()
    {
        // Arrange
        var getManyBooksDto = new GetManyBooksDto { PriceFrom = 300, PriceTo = 400 };

        // Act
        var result = await _bookService.GetAllAsync(getManyBooksDto);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
    }

    [Fact]
    public async Task GetAllAsync_WithPublisherFilter_ShouldSuccess()
    {
        // Arrange
        var getManyBooksDto = new GetManyBooksDto { PublisherId = 2 };

        // Act
        var result = await _bookService.GetAllAsync(getManyBooksDto);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
    }

    [Fact]
    public async Task GetAllAsync_WithGenreFilter_ShouldSuccess()
    {
        // Arrange
        var getManyBooksDto = new GetManyBooksDto { GenreIds = [GetMockedGenre("Masterpiece").Id] };

        // Act
        var result = await _bookService.GetAllAsync(getManyBooksDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllAsync_WithAuthorFilter_ShouldSuccess()
    {
        // Arrange
        var getManyBooksDto = new GetManyBooksDto { AuthorIds = [1] };

        // Act
        var result = await _bookService.GetAllAsync(getManyBooksDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    private List<Book> GetMockedBooks()
    {
        var tolkien = new Author { Id = 1, Name = "J.R.R. Tolkien" };
        var tolkienPublisher = new Publisher { Id = 1, Name = "Some Tolkien Publisher" };
        return new List<Book>
        {
            new()
            {
                Id = 1,
                Isbn = "978-1-56619-909-4",
                Name = "The Lord of the Rings",
                Price = 490,
                Publisher = tolkienPublisher,
                Genres = [GetMockedGenre("Fantasy"), GetMockedGenre("Masterpiece")],
                Authors = [tolkien],
            },
            new()
            {
                Id = 2,
                Isbn = "978-1-56619-909-5",
                Name = "The Hobbit",
                Price = 300,
                Publisher = tolkienPublisher,
                Genres = [GetMockedGenre("Fantasy"), GetMockedGenre("Shitty")],
                Authors = [tolkien],
            },
            new()
            {
                Id = 3,
                Isbn = "978-1-56619-909-6",
                Name = "50 Shades of Grey",
                Price = 69,
                PublisherId = 2,
                Genres = [GetMockedGenre("Romance"), GetMockedGenre("Shitty")],
                Authors = [new Author { Id = 2, Name = "E.L. James" }],
            },
            new()
            {
                Id = 4,
                Isbn = "978-1-56619-909-7",
                Name = "Smoke on the Water",
                Price = 420,
                PublisherId = 3,
                Genres = [GetMockedGenre("Romance"), GetMockedGenre("Masterpiece")],
                Authors = [new Author { Id = 3, Name = "Deep Purple" }],
            },
        };
    }

    private Genre GetMockedGenre(string genreName)
    {
        return _genreDict[genreName];
    }

    private Dictionary<string, Genre> CreateMockedGenreDictionary()
    {
        return new Dictionary<string, Genre>
        {
            {
                "Fantasy",
                new Genre { Id = 1, Name = "Fantasy" }
            },
            {
                "Masterpiece",
                new Genre { Id = 2, Name = "Masterpiece" }
            },
            {
                "Romance",
                new Genre { Id = 3, Name = "Romance" }
            },
            {
                "Shitty",
                new Genre { Id = 4, Name = "Shitty" }
            },
        };
    }
}
