using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApiApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductsController(ProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _service.GetByIdAsync(id);
            if (product == null) return NotFound("Product not found");
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            await _service.AddAsync(product);
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            if (id != product.Id) return BadRequest("ID mismatch");
            await _service.UpdateAsync(product);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> ByCategory(int categoryId)
            => Ok(await _service.GetByCategoryAsync(categoryId));

        [HttpGet("category/{categoryId}/total")]
        public async Task<IActionResult> CategoryTotal(int categoryId)
            => Ok(await _service.GetTotalPriceByCategoryAsync(categoryId));

        [HttpGet("total-per-category")]
        public async Task<IActionResult> TotalPerCategory()
            => Ok(await _service.GetTotalPricePerCategoryAsync());
    }
}

//////////////////////////////////////////


using System.Text.Json.Serialization;
using Data;
using Domain.Models;
using Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Configure JSON options
// ----------------------
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

// ----------------------
// Add services & DbContext
// ----------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TestDb")); // ✅ In-memory DB

builder.Services.AddScoped<ProductService>();
builder.Services.AddControllers(); // Needed for ProductController

// ----------------------
// Build the app
// ----------------------
var app = builder.Build();

// ----------------------
// Seed fake data
// ----------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Categories.Any())
    {
        var electronics = new Category { Name = "Electronics" };
        var food = new Category { Name = "Food" };

        context.Categories.AddRange(electronics, food);

        context.Products.AddRange(
            new Product { Name = "Laptop", Price = 1500, Category = electronics },
            new Product { Name = "Phone", Price = 900, Category = electronics },
            new Product { Name = "Burger", Price = 10, Category = food }
        );

        context.SaveChanges();
    }
}

// ----------------------
// Configure middleware
// ----------------------
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ----------------------
// Example Todo API
// ----------------------
var sampleTodos = new Todo[] {
    new(1, "Walk the dog"),
    new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
    new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
    new(4, "Clean the bathroom"),
    new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
};

var todosApi = app.MapGroup("/todos");
todosApi.MapGet("/", () => sampleTodos);
todosApi.MapGet("/{id}", (int id) =>
    sampleTodos.FirstOrDefault(a => a.Id == id) is { } todo
        ? Results.Ok(todo)
        : Results.NotFound());

// ----------------------
// Run the app
// ----------------------
app.Run();

// ----------------------
// Todo record + JSON source gen
// ----------------------
public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

[JsonSerializable(typeof(Todo[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
//////////



json:

{
    "ConnectionStrings": {
        "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=WebApiDb;Trusted_Connection=True;"
    },
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*"
}
