using Bogus;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data;

public static class DataGenerator
{
    public static readonly List<User> Users = [];
    public static readonly List<Book> Books = [];
    public static readonly List<Publisher> Publishers = [];
    public static readonly List<Image> Images = [];
    public static readonly List<Author> Authors = [];
    public static readonly List<Rating> Ratings = [];
    public static readonly List<WishlistItem> WishlistItems = [];
    public static readonly List<Order> Orders = [];
    public static readonly List<OrderItem> OrderItems = [];
    public static readonly List<Genre> Genres = [];
    public static readonly List<GenreAssignment> GenreAssignments = [];
    public static readonly List<Authorship> Authorships = [];

    private static int _uniqueIsbnPart = 9999;
    private static int _uniqueUsernameSuffix = 0;
    private static readonly int _SEED = 6969;
    private static readonly Random _rand = new(_SEED);
    private static readonly Dictionary<string, int> _idDict = [];

    public static void Seed(this ModelBuilder modelBuilder)
    {
        InitBogusData();

        modelBuilder.Entity<Image>().HasData(Images);
        modelBuilder.Entity<User>().HasData(Users);
        modelBuilder.Entity<Publisher>().HasData(Publishers);
        modelBuilder.Entity<Author>().HasData(Authors);
        modelBuilder.Entity<Book>().HasData(Books);
        modelBuilder.Entity<Rating>().HasData(Ratings);
        modelBuilder.Entity<WishlistItem>().HasData(WishlistItems);
        modelBuilder.Entity<Order>().HasData(Orders);
        modelBuilder.Entity<OrderItem>().HasData(OrderItems);
        modelBuilder.Entity<Genre>().HasData(Genres);
        modelBuilder.Entity<GenreAssignment>().HasData(GenreAssignments);
        modelBuilder.Entity<Authorship>().HasData(Authorships);
    }

    private static void InitBogusData()
    {
        GetBogusData(GetGenreGenerator, 10, Genres);

        GetBogusData(() => GetAuthorGenerator(), 15, Authors);

        // Generate 10 Publishers and 1 to 7 Books for each of them
        GetBogusData(GetPublisherGenerator, 10, Publishers)
            .ForEach(p =>
                GetBogusData(() => GetBookGenerator(p.Id), _rand.Next(1, 8), Books)
                    .ForEach(b =>
                    {
                        var genreCount = _rand.Next(1, 5);
                        var shouldAssignPrimaryGenre = true;
                        if (Genres.Count >= genreCount)
                        {
                            Genres
                                .Slice(_rand.Next(0, Genres.Count - genreCount), genreCount)
                                .ForEach(g =>
                                {
                                    GetBogusData(
                                        () =>
                                            GetGenreAssignmentGenerator(
                                                b.Id,
                                                g.Id,
                                                shouldAssignPrimaryGenre
                                            ),
                                        1,
                                        GenreAssignments
                                    );

                                    shouldAssignPrimaryGenre = false;
                                });
                        }
                        else
                            GetBogusData(
                                () => GetGenreAssignmentGenerator(b.Id),
                                genreCount,
                                GenreAssignments
                            );

                        var authorCount = _rand.NextDouble() < 0.8 ? 1 : _rand.Next(2, 4);
                        if (Authors.Count >= authorCount)
                            Authors
                                .Slice(_rand.Next(0, Authors.Count - authorCount), authorCount)
                                .ForEach(a =>
                                    GetBogusData(
                                        () => GetAuthorshipGenerator(a.Id, b.Id),
                                        1,
                                        Authorships
                                    )
                                );
                        else
                            GetBogusData(
                                () => GetAuthorshipGenerator(null, b.Id),
                                authorCount,
                                Authorships
                            );
                    })
            );

        GetBogusData(GetUserGenerator, 15, Users)
            .ForEach(u =>
            {
                var wishlistItemCount = _rand.Next(0, 5);
                if (Books.Count >= wishlistItemCount)
                    Books
                        .Slice(_rand.Next(0, Books.Count - wishlistItemCount), wishlistItemCount)
                        .ForEach(b =>
                            GetBogusData(
                                () => GetWishlistItemGenerator(u.Id, b.Id),
                                1,
                                WishlistItems
                            )
                        );
                else
                    GetBogusData(
                        () => GetWishlistItemGenerator(u.Id),
                        wishlistItemCount,
                        WishlistItems
                    );

                var orderCount = _rand.Next(0, 5);
                GetBogusData(() => GetOrderGenerator(u.Id), orderCount, Orders)
                    .ForEach(p =>
                    {
                        var orderItemCount = _rand.Next(1, 5);
                        if (Books.Count >= orderItemCount)
                            Books
                                .Slice(_rand.Next(0, Books.Count - orderItemCount), orderItemCount)
                                .ForEach(b =>
                                    GetBogusData(
                                        () => GetOrderItemGenerator(p.Id, b.Id),
                                        1,
                                        OrderItems
                                    )
                                );
                        else
                            GetBogusData(
                                () => GetOrderItemGenerator(p.Id),
                                orderItemCount,
                                OrderItems
                            );
                    });
            });

        GetBogusData(() => GetImageGenerator(), 20, Images);

        // Generate Ratings for Books by Users, 1 to 5 Ratings for each Book
        foreach (var book in Books)
        {
            GetBogusData(
                () =>
                    GetRatingGenerator(
                        Users.Count > 0 ? Users[_rand.Next(0, Users.Count)].Id : null,
                        book.Id
                    ),
                _rand.Next(1, 4),
                Ratings
            );
            GetBogusData(() => GetImageGenerator(book.Id), 1, Images);
        }
    }

    private static Faker<T> InitFaker<T>()
        where T : BaseEntity
    {
        return new Faker<T>()
            .UseSeed(_SEED)
            .RuleFor(
                e => e.Id,
                (_, e) =>
                {
                    var key = e.GetType().ToString();
                    if (!_idDict.TryAdd(key, 1))
                        _idDict[key]++;

                    return _idDict[key];
                }
            )
            .RuleFor(
                e => e.CreatedAt,
                f =>
                    f.Date.Past(4, new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc))
                        .ToUniversalTime()
            )
            .RuleFor(
                e => e.UpdatedAt,
                (f, e) => (e.CreatedAt + f.Date.Timespan()).ToUniversalTime()
            );
    }

    private static List<T> GetBogusData<T>(
        Func<Faker<T>> getGenerator,
        int numOfEntities,
        List<T> entityStorage
    )
        where T : BaseEntity
    {
        var dataGenerator = getGenerator();
        var generatedEntities = dataGenerator.Generate(numOfEntities);
        entityStorage.AddRange(generatedEntities);
        return generatedEntities;
    }

    private static Faker<WishlistItem> GetWishlistItemGenerator(
        int? userId = null,
        int? bookId = null
    )
    {
        return InitFaker<WishlistItem>()
            .RuleFor(wi => wi.UserId, _ => userId ?? GetBogusData(GetUserGenerator, 1, Users)[0].Id)
            .RuleFor(
                wi => wi.BookId,
                _ => bookId ?? GetBogusData(() => GetBookGenerator(), 1, Books)[0].Id
            );
    }

    private static Faker<User> GetUserGenerator()
    {
        return InitFaker<User>()
            .RuleFor(u => u.Username, f => $"{f.Internet.UserName()}{_uniqueUsernameSuffix--:000}")
            .RuleFor(
                u => u.ProfilePhotoId,
                _ => GetBogusData(() => GetImageGenerator(), 1, Images)[0].Id
            );
    }

    private static Faker<Publisher> GetPublisherGenerator()
    {
        return InitFaker<Publisher>()
            .RuleFor(p => p.Name, f => f.Company.CompanyName())
            .RuleFor(
                p => p.ProfilePhotoId,
                _ => GetBogusData(() => GetImageGenerator(), 1, Images)[0].Id
            );
    }

    private static Faker<Book> GetBookGenerator(int? publisherId = null)
    {
        return InitFaker<Book>()
            .RuleFor(b => b.Isbn, f => f.Random.Replace($"###-##-{_uniqueIsbnPart--:0000}-###-#"))
            .RuleFor(b => b.Name, f => f.Commerce.ProductName())
            .RuleFor(b => b.Description, f => f.Lorem.Paragraph())
            .RuleFor(b => b.Price, f => f.Random.Number(120, 450))
            .RuleFor(
                b => b.PublisherId,
                _ => publisherId ?? GetBogusData(GetPublisherGenerator, 1, Publishers)[0].Id
            );
    }

    private static Faker<Rating> GetRatingGenerator(int? userId = null, int? bookId = null)
    {
        return InitFaker<Rating>()
            .RuleFor(r => r.StarRating, f => f.Random.Number(0, 5))
            .RuleFor(r => r.UserId, _ => userId ?? GetBogusData(GetUserGenerator, 1, Users)[0].Id)
            .RuleFor(
                r => r.BookId,
                _ => bookId ?? GetBogusData(() => GetBookGenerator(), 1, Books)[0].Id
            );
    }

    private static Faker<Author> GetAuthorGenerator(int? imageId = null)
    {
        return InitFaker<Author>()
            .RuleFor(a => a.Name, f => f.Name.FullName())
            .RuleFor(
                a => a.ProfilePhotoId,
                _ => imageId ?? GetBogusData(() => GetImageGenerator(), 1, Images)[0].Id
            );
    }

    private static Faker<Authorship> GetAuthorshipGenerator(
        int? authorId = null,
        int? bookId = null
    )
    {
        return InitFaker<Authorship>()
            .RuleFor(
                ash => ash.AuthorId,
                _ => authorId ?? GetBogusData(() => GetAuthorGenerator(), 1, Authors)[0].Id
            )
            .RuleFor(
                ash => ash.BookId,
                _ => bookId ?? GetBogusData(() => GetBookGenerator(), 1, Books)[0].Id
            );
    }

    private static Faker<Image> GetImageGenerator(int? bookId = null)
    {
        return InitFaker<Image>()
            .UseSeed(_rand.Next())
            .RuleFor(
                i => i.FilePath,
                f =>
                    bookId != null
                        ? f.Random.ArrayElement(
                            [
                                "assets/img/example-cover-1.jpg",
                                "assets/img/example-cover-2.jpg",
                                "assets/img/example-cover-3.jpg",
                                "assets/img/example-cover-4.jpg",
                            ]
                        )
                        : f.System.FilePath()
            )
            .RuleFor(i => i.Alt, f => $"{f.Commerce.ProductAdjective()} {f.Commerce.Product()}")
            .RuleFor(i => i.BookId, _ => bookId);
    }

    private static Faker<Order> GetOrderGenerator(int? userId = null)
    {
        return InitFaker<Order>()
            .RuleFor(p => p.TotalPrice, f => f.Random.Number(120, 2500))
            .RuleFor(p => p.UserId, _ => userId ?? GetBogusData(GetUserGenerator, 1, Users)[0].Id);
    }

    private static Faker<OrderItem> GetOrderItemGenerator(int? orderId = null, int? bookId = null)
    {
        return InitFaker<OrderItem>()
            .RuleFor(pi => pi.Price, f => f.Random.Number(120, 350))
            .RuleFor(
                pi => pi.OrderId,
                _ => orderId ?? GetBogusData(() => GetOrderGenerator(), 1, Orders)[0].Id
            )
            .RuleFor(
                pi => pi.BookId,
                _ => bookId ?? GetBogusData(() => GetBookGenerator(), 1, Books)[0].Id
            );
    }

    private static Faker<Genre> GetGenreGenerator()
    {
        return InitFaker<Genre>().RuleFor(g => g.Name, f => f.Commerce.Categories(1)[0]);
    }

    private static Faker<GenreAssignment> GetGenreAssignmentGenerator(
        int? bookId = null,
        int? genreId = null,
        bool isPrimary = false
    )
    {
        return InitFaker<GenreAssignment>()
            .RuleFor(
                ga => ga.GenreId,
                _ => genreId ?? GetBogusData(() => GetGenreGenerator(), 1, Genres)[0].Id
            )
            .RuleFor(
                ga => ga.BookId,
                _ => bookId ?? GetBogusData(() => GetBookGenerator(), 1, Books)[0].Id
            )
            .RuleFor(ga => ga.IsPrimary, _ => isPrimary);
    }
}
