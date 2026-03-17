
using BlogApp.Data.Abstract;
using BlogApp.Data.Concrete;
using BlogApp.Data.Concrete.EfCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();//contoller-view bağlantısı içün

builder.Services.AddDbContext<BlogContext>(options =>
{
    options.UseSqlite(builder.Configuration["ConnectionStrings:sql_connection"]);
});


builder.Services.AddScoped<IPostRepository, EfPostRepository>();
builder.Services.AddScoped<ITagRepository, EfTagRepository>();
builder.Services.AddScoped<ICommentRepository, EfCommentRepository>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Users/Login";
}); //cookie için

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();//bu ve altındaki 2 lide cookie için uygulamada kullanacağımızı belirtme işlemleri
app.UseAuthentication();
app.UseAuthorization();

SeedData.TestVerileriniDoldur(app);

app.MapControllerRoute(
    name: "post_details",

    pattern: "posts/details/{url}",

    defaults: new { controller = "Posts", action = "Details" }
);
app.MapControllerRoute(
    name: "post_by_tag",

    pattern: "posts/tag/{tag}",

    defaults: new { controller = "Posts", action = "Index" }
);
app.MapControllerRoute(
    name: "default",

    pattern: "{controller=Posts}/{action=Index}/{id?}"
);
app.MapControllerRoute(
    name: "user_profile",

    pattern: "profile/{username}",

    defaults: new { controller = "Users", action = "Profile" }
);
app.MapDefaultControllerRoute();//Controller için


app.Run();
