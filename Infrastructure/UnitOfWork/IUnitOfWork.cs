using DataAccessLayer.Entities;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.UnitOfWork;

public interface IUnitOfWork
{
    IRepository<Book> BookRepository { get; }
    IRepository<User> UserRepository { get; }
    IRepository<Author> AuthorRepository { get; }
    IRepository<Publisher> PublisherRepository { get; }
    IRepository<Order> OrderRepository { get; }
    IRepository<OrderItem> OrderItemRepository { get; }
    IRepository<CartItem> CartItemRepository { get; }
    IRepository<Genre> GenreRepository { get; }
    IRepository<WishlistItem> WishlistItemRepository { get; }
    IRepository<Rating> RatingRepository { get; }
    IRepository<GiftCard> GiftCardRepository { get; }
    IRepository<GiftCardCode> GiftCardCodeRepository { get; }
    ImageRepository ImageRepository { get; }

    Task CommitAsync();
    Task CommitWithFileSystemChangesAsync();
    Task<IDbContextTransaction> BeginTransaction();
    void SetManyUnchangedState(params IEnumerable<BaseEntity>?[] entityLists);
    void SetUnchangedState(params BaseEntity?[] entities);
}
