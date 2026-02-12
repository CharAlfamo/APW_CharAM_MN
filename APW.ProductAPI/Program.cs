using APW.Models;
using Microsoft.EntityFrameworkCore;
using APW.ProductAPI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ProductDb>(opt => opt.UseInMemoryDatabase("ProductList"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
var app = builder.Build();

app.MapGet("/Productitems", async (ProductDb db) =>
    await db.Products.ToListAsync());

//app.MapGet("/Productitems/complete", async (ProductDb db) =>
//    await db.Products.Where(t => t.IsComplete).ToListAsync());

app.MapGet("/Productitems/{id}", async (int id, ProductDb db) =>
    await db.Products.FindAsync(id)
        is Product Product
            ? Results.Ok(Product)
            : Results.NotFound());

app.MapPost("/Productitems", async (Product Product, ProductDb db) =>
{
    db.Products.Add(Product);
    await db.SaveChangesAsync();

    return Results.Created($"/Productitems/{Product.Id}", Product);
});

app.MapPut("/Productitems/{id}", async (int id, Product inputProduct, ProductDb db) =>
{
    var Product = await db.Products.FindAsync(id);

    if (Product is null) return Results.NotFound();

    Product.Name = inputProduct.Name;
    //Product.IsComplete = inputProduct.IsComplete;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/Productitems/{id}", async (int id, ProductDb db) =>
{
    if (await db.Products.FindAsync(id) is Product Product)
    {
        db.Products.Remove(Product);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    return Results.NotFound();
});

app.Run();