using BlogApp.Data.Abstract;  // Düzgün namespace
using BlogApp.Entity;
using BlogApp.Data.Concrete.EfCore;
using System.Linq;

namespace BlogApp.Data.Concrete
{
    public class EfTagRepository : ITagRepository
    {
        private readonly BlogContext _context;

        // Constructor ile DbContext inject ediliyor
        public EfTagRepository(BlogContext context)
        {
            _context = context;
        }

        // IQueryable olarak Tagları döndüren property
        public IQueryable<Tag> Tags => _context.Tags;

       

        // Yeni Tag oluşturma metodu
        public void CreateTag(Tag Tag)
        {
            throw new NotImplementedException();
            
            _context.Tags.Add(Tag);
            _context.SaveChanges();
        }
    }
}
