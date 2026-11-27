using FlorMoon.Data;
using FlorMoon.Interfaces;
using FlorMoon.Repository.Interfaces;

namespace FlorMoon.Repository
{
    public class RepositoryWrapper : IRepositoryWrapper
    {
        private readonly AppDbContext _context;
        private IProductRepository _product;
        private ICategoryRepository _category;
        private IUserRepository _user;
        private IWishlistRepository _wishlistRepository;

        public RepositoryWrapper(AppDbContext context)
        {
            _context = context;
        }
        public IProductRepository ProductRepository
        {
            get
            {
                if (_product == null)
                {
                    _product = new ProductRepository(_context);
                }
                return _product;
            }
        }
        public ICategoryRepository CategoryRepository
        {
            get
            {
                if (_category == null)
                {
                    _category = new CategoryRepository(_context);
                }
                return _category;
            }
        }

        public IUserRepository UserRepository
        {
            get
            {
                if (_user == null)
                {
                    _user = new UserRepository(_context);
                }
                return _user;
            }
        }

        public IWishlistRepository WishlistRepository
        {
            get
            {
                if (_wishlistRepository == null)
                {
                    _wishlistRepository = new WishlistRepository(_context);
                }
                return _wishlistRepository;
            }
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
