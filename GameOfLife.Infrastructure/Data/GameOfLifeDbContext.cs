// GameOfLife.Infrastructure/Data/GameDbContext.cs
using Microsoft.EntityFrameworkCore;
using GameOfLife.Infrastructure.Entities;

namespace GameOfLife.Infrastructure.Data
{
    public class GameOfLifeDbContext : DbContext
    {
        public GameOfLifeDbContext(DbContextOptions<GameOfLifeDbContext> options) : base(options)
        {
        }

        public DbSet<BoardEntity> Boards { get; set; }
    }
}


