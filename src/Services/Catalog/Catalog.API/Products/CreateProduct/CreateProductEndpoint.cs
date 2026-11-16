namespace Catalog.API.Products.CreateProduct
{
    public record CreateProductRequest(string Name, List<string> Categories, string Description, string ImageFile, decimal Price);
    public record CreateProductResponse(Guid Id);
    public class CreateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/products", async (CreateProductRequest request, IMediator mediator) =>
            {
                var command = request.Adapt<CreateProductCommand>();
                var result = await mediator.Send(command);
                var response = result.Adapt<CreateProductResponse>();
                return Results.Ok(response);
            }).WithName("CreateProduct")
            .Produces<CreateProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Create a new product")
            .WithDescription("Creates a new product with the specified details");
        }
    }
}
