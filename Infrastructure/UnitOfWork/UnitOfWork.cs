using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly BookHubDbContext _context;

    public IRepository<Book> BookRepository { get; }
    public IRepository<Author> AuthorRepository { get; }
    public IRepository<Publisher> PublisherRepository { get; }
    public IRepository<Order> OrderRepository { get; }
    public IRepository<OrderItem> OrderItemRepository { get; }
    public IRepository<CartItem> CartItemRepository { get; }
    public IRepository<User> UserRepository { get; }
    public IRepository<Genre> GenreRepository { get; }
    public IRepository<Rating> RatingRepository { get; }
    public IRepository<WishlistItem> WishlistItemRepository { get; }
    public IRepository<GiftCard> GiftCardRepository { get; }
    public IRepository<GiftCardCode> GiftCardCodeRepository { get; }
    public ImageRepository ImageRepository { get; }

    public UnitOfWork(BookHubDbContext context, string imagesFolderPath)
    {
        _context = context;
        BookRepository = new Repository<Book>(_context);
        AuthorRepository = new Repository<Author>(_context);
        PublisherRepository = new Repository<Publisher>(_context);
        OrderRepository = new Repository<Order>(_context);
        OrderItemRepository = new Repository<OrderItem>(_context);
        CartItemRepository = new Repository<CartItem>(_context);
        UserRepository = new Repository<User>(_context);
        GenreRepository = new Repository<Genre>(_context);
        RatingRepository = new Repository<Rating>(_context);
        WishlistItemRepository = new Repository<WishlistItem>(_context);
        GiftCardRepository = new Repository<GiftCard>(_context);
        GiftCardCodeRepository = new Repository<GiftCardCode>(_context);
        ImageRepository = new ImageRepository(imagesFolderPath, _context.Images);
    }

    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task CommitWithFileSystemChangesAsync()
    {
        await _context.SaveChangesAsync();
        await ImageRepository.SaveChangesAsync();
    }

    public async Task<IDbContextTransaction> BeginTransaction()
    {
        var transactionHandler = await _context.Database.BeginTransactionAsync();
        return transactionHandler;
    }

    public void SetManyUnchangedState(params IEnumerable<BaseEntity>?[] entityLists)
    {
        foreach (IEnumerable<BaseEntity>? entityList in entityLists)
        {
            entityList?.ToList().ForEach(e => _context.Entry(e).State = EntityState.Unchanged);
        }
    }

    public void SetUnchangedState(params BaseEntity?[] entities)
    {
        entities
            .Where(e => e != null)
            .ToList()
            .ForEach(e => _context.Entry(e!).State = EntityState.Unchanged);
    }
}
