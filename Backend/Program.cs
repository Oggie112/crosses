
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IGameRepository, InMemoryGameRepository>();
builder.Services.AddTransient<GameService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
var app = builder.Build();
app.UseCors();

app.MapPost("/api", (GameService service) =>
{
    try
    {
        var game = service.NewGame();
        Console.WriteLine("gameservice called");
        return Results.Ok(game);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }
});

app.MapPost("/api/{Id}/move", (Guid Id, Move move, GameService service) => {
    var updatedGame = service.MakeMove(Id, move);
    return Results.Ok(updatedGame);
});
app.Run();
