using BlogApp.Data.Abstract;  // Düzgün namespace
using BlogApp.Entity;
using BlogApp.Data.Concrete.EfCore;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Data.Concrete
{
    public class EfPostRepository : IPostRepository
    {
        private readonly BlogContext _context;

        // Constructor ile DbContext inject ediliyor
        public EfPostRepository(BlogContext context)
        {
            _context = context;
        }

        // IQueryable olarak Postları döndüren property
        public IQueryable<Post> Posts => _context.Posts;

        // Yeni post oluşturma metodu
        public void CreatePost(Post post)
        {
            _context.Posts.Add(post);
            _context.SaveChanges();
        }

        public void EditPost(Post post)
        {
            var entity = _context.Posts.FirstOrDefault(i => i.PostId == post.PostId);

            if (entity !=null)
            {
                entity.Title = post.Title;
                entity.Description = post.Description;
                entity.Content = post.Content;
                entity.Url = post.Url;
                entity.IsActive = post.IsActive;

                _context.SaveChanges();
            }
        }

        public void EditPost(Post post, int[] tagIds)
        {
            var entity = _context.Posts.Include(i=>i.Tags).FirstOrDefault(i => i.PostId == post.PostId);

            if (entity !=null)
            {
                entity.Title = post.Title;
                entity.Description = post.Description;
                entity.Content = post.Content;
                entity.Url = post.Url;
                entity.IsActive = post.IsActive;

                entity.Tags = _context.Tags.Where(tag => tagIds.Contains(tag.TagId)).ToList();

                _context.SaveChanges();
            }
        }
    }
}
