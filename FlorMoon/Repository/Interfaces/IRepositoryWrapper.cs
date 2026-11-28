using FlorMoon.Interfaces;
using FlorMoon.Repository.Interfaces;

namespace FlorMoon.Repository.Interfaces
{
    public interface IRepositoryWrapper
    {
        IProductRepository ProductRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        IUserRepository UserRepository { get; }
        IWishlistRepository WishlistRepository { get; }
        IShoppingCartRepository ShoppingCartRepository { get; }
        IShoppingCartItemRepository ShoppingCartItemRepository { get; }
        IOrderRepository OrderRepository { get; }
        IOrderItemRepository OrderItemRepository { get; }
        IReviewRepository ReviewRepository { get; }
        void Save();
    }
}
