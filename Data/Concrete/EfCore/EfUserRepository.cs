using BlogApp.Data.Abstract;  // Düzgün namespace
using BlogApp.Entity;
using BlogApp.Data.Concrete.EfCore;
using System.Linq;

namespace BlogApp.Data.Concrete
{
    public class EfUserRepository : IUserRepository
    {
        private readonly BlogContext _context;

        // Constructor ile DbContext inject ediliyor
        public EfUserRepository(BlogContext context)
        {
            _context = context;
        }

        // IQueryable olarak Tagları döndüren property
        public IQueryable<User> Users => _context.Users;

        

        // Yeni Tag oluşturma metodu
        public void CreateUser(User user)
        {
            
            _context.Users.Add(user);
            _context.SaveChanges();
        }
    }
}
