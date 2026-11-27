var builder = WebApplication.CreateBuilder(args);

// Register Carter
builder.Services.AddCarter();

// Register MediatR with Pipeline Behaviors
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Register FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Register Marten
builder.Services.AddMarten(options =>
{
    options.Connection(
        builder.Configuration.GetConnectionString("DefaultConnection")!);
}).UseLightweightSessions();

// Register Exception Handling
builder.Services.AddExceptionHandler<CustomExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure Middleware
app.UseExceptionHandler(options => { });

// Map Carter endpoints
app.MapCarter();

app.Run();
