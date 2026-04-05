using GameOfLife.Core.Interfaces;
using FluentValidation;
using FluentValidation.AspNetCore;
using GameOfLife.Infrastructure.Data;
using GameOfLife.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(typeof(GameOfLife.Api.Validators.CreateBoardRequestValidator).Assembly);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ SQLite
builder.Services.AddDbContext<GameOfLifeDbContext>(options =>
    options.UseSqlite("Data Source=gameoflife.db"));

// ✅ Services
builder.Services.AddScoped<IGameOfLifeService, GameOfLifeService>();
builder.Services.AddScoped<BoardRepository>();

var app = builder.Build();

// ✅ Ensure DB is created (simple + effective for take-home)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GameOfLifeDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global exception middleware
app.UseMiddleware<GameOfLife.Api.Middleware.ApiExceptionMiddleware>();

// Configure API behavior for model state validation responses
app.Use(async (context, next) =>
{
    if (!context.Request.Path.StartsWithSegments("/api"))
    {
        await next();
        return;
    }

    await next();
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();