using Hackerrank_Product_Manager.Data;
using Hackerrank_Product_Manager.Service;

var builder = WebApplication.CreateBuilder(args);

// Register our simple in-memory ProductContext and service.
builder.Services.AddSingleton<ProductContext>();
builder.Services.AddScoped<IProductCollectionService, ProductCollectionService>();
// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Seed our in-memory data store.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProductContext>();
    ProductSeed.SeedProducts(context);
}

app.Run();
