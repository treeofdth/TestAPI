using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerUI;
using Swashbuckle.AspNetCore.Swagger;
using MyAPI.Models;
using MyAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("ProductsDb"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//GET all products
app.MapGet("/api/products", async (AppDbContext db) => await db.Products.ToListAsync());

//GET product by id
app.MapGet("/api/products/{id}", async (int id, AppDbContext db) => await db.Products.FindAsync(id) is Product product ? Results.Ok(product) : Results.NotFound());

//POST create product
app.MapPost("/api/products", async (Product product, AppDbContext db) =>
{
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{product.Id}", product);
});

//PUT update product
app.MapPut("/api/products/{id}", async (int id, Product updatedProduct, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null) return Results.NotFound();

    product.Name = updatedProduct.Name;
    product.Price = updatedProduct.Price;
    product.Category = updatedProduct.Category;

    await db.SaveChangesAsync();
    return Results.Ok(product);
});

//DELETE product
app.MapDelete("/api/products/{id}", async (int id, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null) return Results.NotFound();

    db.Products.Remove(product);
    db.SaveChangesAsync();
    return Results.NoContent();
});

//adding test data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Laptop", Price = 50000, Category = "Electronics" },
            new Product { Name = "Mouse", Price = 1500, Category = "Electronics" },
            new Product { Name = "Book", Price = 800, Category = "Books" }
            );
    }
}

app.Run();
