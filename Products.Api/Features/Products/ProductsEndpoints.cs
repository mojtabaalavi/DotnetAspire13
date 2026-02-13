using Carter;
using Products.Domain.Products;

namespace Products.Api.Features.Products;

public record ProductRequest(string Name, decimal Price);

public record ProductResponse(int Id, string Name, decimal Price);

public class ProductsEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products/{id:int}", async (int id, ProductService productService) =>
        {
            var product = await productService.GetByIdAsync(id);
            if (product is null)
            {
                return Results.NotFound($"Product with ID {id} not found.");
            }
            
            var response = new ProductResponse(product.Id, product.Name, product.Price);
            return Results.Ok(response);
        });
        
        app.MapPost("/products", async (ProductRequest request, ProductService productService) =>
        {
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price
            };
            
            await productService.AddAsync(product);
            return Results.Created($"/products/{product.Id}", product);
        });

        app.MapPut("/products/{id:int}", async (int id, ProductRequest request, ProductService productService) =>
        {
            var existingProduct = await productService.GetByIdAsync(id);
            if (existingProduct is null)
            {
                return Results.NotFound($"Product with ID {id} not found.");
            }

            existingProduct.Name = request.Name;
            existingProduct.Price = request.Price;
            
            await productService.UpdateAsync(existingProduct);
            return Results.NoContent();
        });

        app.MapDelete("/products/{id:int}", async (int id, ProductService productService) =>
        {
            await productService.DeleteAsync(id);
            return Results.NoContent();
        });
    }
}