// GameOfLife.Infrastructure/Repositories/BoardRepository.cs
using System.Text.Json;
using GameOfLife.Infrastructure.Data;
using GameOfLife.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameOfLife.Infrastructure.Repositories
{
    public class BoardRepository
    {
        private readonly GameOfLifeDbContext _context;

        public BoardRepository(GameOfLifeDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> CreateAsync(bool[][] cells)
        {
            var entity = new BoardEntity
            {
                Id = Guid.NewGuid(),
                StateJson = JsonSerializer.Serialize(cells)
            };

            _context.Boards.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        public async Task<bool[][]?> GetAsync(Guid id)
        {
            var entity = await _context.Boards.FindAsync(id);

            if (entity == null)
                return null;

            return JsonSerializer.Deserialize<bool[][]>(entity.StateJson);
        }

        public async Task UpdateAsync(Guid id, bool[][] cells)
        {
            var entity = await _context.Boards.FindAsync(id);

            if (entity == null)
                return;

            entity.StateJson = JsonSerializer.Serialize(cells);
            await _context.SaveChangesAsync();
        }
    }
}
