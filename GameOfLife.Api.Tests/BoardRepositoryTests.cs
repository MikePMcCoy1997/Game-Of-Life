using System;
using System.Threading.Tasks;
using Xunit;
using GameOfLife.Infrastructure.Repositories;
using GameOfLife.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameOfLife.Api.Tests
{
    public class BoardRepositoryTests
    {
        private GameOfLifeDbContext CreateInMemoryContext(string name)
        {
            var options = new DbContextOptionsBuilder<GameOfLifeDbContext>()
                .UseInMemoryDatabase(databaseName: name)
                .Options;

            return new GameOfLifeDbContext(options);
        }

        private static bool AreEqual(bool[][] a, bool[][] b)
        {
            if (a == null || b == null) return a == b;
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].Length != b[i].Length) return false;
                for (int j = 0; j < a[i].Length; j++)
                {
                    if (a[i][j] != b[i][j]) return false;
                }
            }
            return true;
        }

        [Fact]
        public async Task CreateAsync_Persists_And_GetAsync_ReturnsSame()
        {
            using var context = CreateInMemoryContext("repo_create_get");
            var repo = new BoardRepository(context);

            var cells = new bool[][]
            {
                new bool[] { true, false },
                new bool[] { false, true }
            };

            var id = await repo.CreateAsync(cells);

            Assert.NotEqual(Guid.Empty, id);

            var got = await repo.GetAsync(id);

            Assert.True(AreEqual(cells, got));
        }

        [Fact]
        public async Task GetAsync_NonExisting_ReturnsNull()
        {
            using var context = CreateInMemoryContext("repo_get_nonexisting");
            var repo = new BoardRepository(context);

            var got = await repo.GetAsync(Guid.NewGuid());

            Assert.Null(got);
        }

        [Fact]
        public async Task UpdateAsync_NonExisting_DoesNotThrow()
        {
            using var context = CreateInMemoryContext("repo_update_nonexisting");
            var repo = new BoardRepository(context);

            var cells = new bool[][] { new bool[] { true } };

            await repo.UpdateAsync(Guid.NewGuid(), cells);

            // no exception means pass
            Assert.True(true);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesExisting()
        {
            using var context = CreateInMemoryContext("repo_update_existing");
            var repo = new BoardRepository(context);

            var original = new bool[][] { new bool[] { true } };
            var id = await repo.CreateAsync(original);

            var updated = new bool[][] { new bool[] { false } };

            await repo.UpdateAsync(id, updated);

            var got = await repo.GetAsync(id);

            Assert.True(AreEqual(updated, got));
        }
    }
}
