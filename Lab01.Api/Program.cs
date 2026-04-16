using Lab01.Api.Data;
using Lab01.Api.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClientApps", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowClientApps");

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();

    if (!dbContext.Categories.Any())
    {
        dbContext.Categories.AddRange(
        [
            new Category { Name = "Phones", Description = "Smartphones and accessories" },
            new Category { Name = "Laptops", Description = "Portable computers" },
            new Category { Name = "Tablets", Description = "Tablet devices for work and fun" }
        ]);
        dbContext.SaveChanges();
    }

    if (!dbContext.Products.Any())
    {
        dbContext.Products.AddRange(
        [
            new Product { Name = "iPhone 15", Price = 999.99m, ImageUrl = "https://picsum.photos/seed/iphone15/800/500", CategoryId = 1 },
            new Product { Name = "Samsung S24", Price = 899.99m, ImageUrl = "https://picsum.photos/seed/galaxys24/800/500", CategoryId = 1 },
            new Product { Name = "Dell XPS 13", Price = 1299.99m, ImageUrl = "https://picsum.photos/seed/dellxps13/800/500", CategoryId = 2 },
            new Product { Name = "MacBook Air M3", Price = 1499.99m, ImageUrl = "https://picsum.photos/seed/macbookairm3/800/500", CategoryId = 2 },
            new Product { Name = "iPad Air", Price = 699.99m, ImageUrl = "https://picsum.photos/seed/ipadair/800/500", CategoryId = 3 },
            new Product { Name = "Galaxy Tab S9", Price = 749.99m, ImageUrl = "https://picsum.photos/seed/galaxytabs9/800/500", CategoryId = 3 }
        ]);
        dbContext.SaveChanges();
    }
}

app.Run();
