using LiveryGenerator.Api.Auth;
using LiveryGenerator.Api.ErrorHandling;
using LiveryGenerator.Application.Ratings;
using LiveryGenerator.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// HTTP-слой
builder.Services.AddControllers(options => options.Filters.Add<DomainExceptionFilter>());
builder.Services.AddProblemDetails();
builder.Services.AddApiAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddAuthorization();

// Сценарии (Application) и их зависимости (Infrastructure)
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<RatingService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(); // 401 и 404 маршрута тоже в виде ProblemDetails
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
