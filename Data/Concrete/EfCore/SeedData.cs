using BlogApp.Entity;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Data.Concrete.EfCore
{
    public static class SeedData
    {
        public static void TestVerileriniDoldur(IApplicationBuilder app)
        {
            var context = app.ApplicationServices.CreateScope().ServiceProvider.GetService<BlogContext>();

            if (context != null)
            {
                if (context.Database.GetPendingMigrations().Any())
                {
                    context.Database.Migrate();
                }

                if (!context.Tags.Any())
                {
                    context.Tags.AddRange(
                        new Tag { Text = "Web Programlama", Url= "web-programlama",Color=TagColors.secondary},
                    new Tag { Text = "backend",Url="backend",Color=TagColors.danger },
                    new Tag { Text = "frontend",Url="frontend" ,Color=TagColors.primary },
                    new Tag { Text = "fullstack" ,Url="fullstack" ,Color=TagColors.success },
                    new Tag { Text = "php" ,Url="php" ,Color=TagColors.warning});
                    context.SaveChanges();
                }

                if (!context.Users.Any())
                {
                    context.Users.AddRange(
                        new User { UserName = "sadikturan",Name="Saık  Turan",Email="info@sadikturan.com",Password="123456",Image="foto.jpg" },
                        new User { UserName = "aseltan",Name="Asel Tan",Email="info@aseltan.com",Password="123456",Image="foto.jpg" }
                    );
                    context.SaveChanges();
                }

                if (!context.Posts.Any())
                {
#pragma warning disable CS8601 // Possible null reference assignment.
                    context.Posts.AddRange(
                        new Post
                        {
                            Title = "Asp.net core",
                            Description = "Asp dersleri",
                            Content = "Asp dersleri",
                            Url = "aspnet-core",
                            IsActive = true,
                            PublishedOn = DateTime.Now.AddDays(-10),
                            Tags = context.Tags.Take(3).ToList(),
                            Image = "BARTU.jpg",
                            UserId = 1,
                            Comments = new List<Comment>
                            {
                                new Comment{Text="iyi bir kurs",PublishedOn=DateTime.Now.AddDays(-30),UserId=1 },
                                 new Comment{Text="faydalı",PublishedOn=new DateTime(),UserId=2 }

                            },
                            User = context.Users.FirstOrDefault()
                        },

                         new Post
                         {
                             Title = "Django",
                            Description = "Django dersleri",
                             Content = "Django dersleri",
                             Url = "django",
                             IsActive = true,
                             PublishedOn = DateTime.Now.AddDays(-30),
                             Tags = context.Tags.Take(3).ToList(),
                             Image = "BARTU.jpg",
                             UserId = 1,
                             User = context.Users.FirstOrDefault()
                         },
                        new Post
                        {
                            Title = "Web Tasarım",
                            Description = "Web tasarım dersleri",
                            Content = "Web Taasrım Dersleri",
                            Url = "web-tasarim",
                            IsActive = true,
                            PublishedOn = DateTime.Now.AddDays(-50),
                            Tags = context.Tags.Take(3).ToList(),
                            Image = "BARTU.jpg",
                            UserId = 1,
                            User = context.Users.FirstOrDefault()
                        },
                        new Post
                        {
                            Title = "Angular",
                            Description = "Angular dersleri",
                            Content = "Angular Dersleri",
                            Url = "angular",
                            IsActive = true,
                            PublishedOn = DateTime.Now.AddDays(-70),
                            Tags = context.Tags.Take(3).ToList(),
                            Image = "BARTU.jpg",
                            UserId = 1,
                            User = context.Users.FirstOrDefault()
                        },
                        new Post
                        {
                            Title = "React Dersleri",
                            Description = "React dersleri",
                            Content = "React Dersleri",
                            Url = "react",
                            IsActive = true,
                            PublishedOn = DateTime.Now.AddDays(-40),
                            Tags = context.Tags.Take(3).ToList(),
                            Image = "BARTU.jpg",
                            UserId = 1,
                            User = context.Users.FirstOrDefault()
                        },

new Post
{
    Title = "php",
    Description = "php dersleri",
    Content = "php dersleri",
    Url = "php",
    IsActive = true,
    PublishedOn = DateTime.Now.AddDays(-5),
    Tags = context.Tags.Take(2).ToList(),
    Image = "BARTU.jpg",
    UserId = 2,
    User = context.Users.FirstOrDefault()
}
                    );
#pragma warning restore CS8601 // Possible null reference assignment.
                    context.SaveChanges();
                    
                }
            }
        }
    }
}