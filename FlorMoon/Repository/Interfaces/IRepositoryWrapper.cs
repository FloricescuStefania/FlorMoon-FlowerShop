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
        void Save();
    }
}
