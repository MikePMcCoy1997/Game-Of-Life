using System;
using Xunit;
using Moq;
using System.Threading.Tasks;
using GameOfLife.Core.Interfaces;
using GameOfLife.Core.Exceptions;
using GameOfLife.Infrastructure.Repositories;
using GameOfLife.Api.Models.Dtos.Requests;
using GameOfLife.Api.Models.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;
using GameOfLife.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameOfLife.Api.Tests
{
    public class BoardsControllerTests
    {
        private BoardsController CreateController(IGameOfLifeService game, GameOfLifeDbContext context)
        {
            var repo = new BoardRepository(context);
            return new BoardsController(game, repo);
        }

        private GameOfLifeDbContext CreateInMemoryContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<GameOfLifeDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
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
        public async Task CreateBoard_InvalidRequest_ReturnsBadRequest()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("CreateBoard_InvalidRequest");
            var controller = CreateController(gameMock.Object, context);

            var result = await controller.CreateBoard(null);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateBoard_ValidRequest_ReturnsId()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("CreateBoard_ValidRequest");
            var controller = CreateController(gameMock.Object, context);

            var req = new CreateBoardRequest { Cells = new bool[][] { new bool[] { true } } };

            var result = await controller.CreateBoard(req) as OkObjectResult;

            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var response = result.Value as BoardResponse;
            Assert.NotNull(response);
            Assert.IsType<Guid>(response.Id);
            Assert.NotEqual(Guid.Empty, response.Id);
            Assert.True(AreEqual(req.Cells, response.Cells));
        }

        [Fact]
        public async Task GetNext_NotFound_ReturnsNotFound()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetNext_NotFound");
            var controller = CreateController(gameMock.Object, context);

            var result = await controller.GetNext(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetNext_ReturnsNextState()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetNext_ReturnsNextState");
            var controller = CreateController(gameMock.Object, context);

            // seed board
            var repo = new BoardRepository(context);
            var id = await repo.CreateAsync(new bool[][] { new bool[] { true, false } });

            var nextState = new bool[][] { new bool[] { false, false } };
            gameMock.Setup(g => g.GetNextState(It.IsAny<bool[][]>())).Returns(nextState);

            var result = await controller.GetNext(id) as OkObjectResult;

            Assert.NotNull(result);
            var resp = result.Value as BoardResponse;
            Assert.NotNull(resp);
            Assert.Equal(id, resp.Id);
            Assert.True(AreEqual(nextState, resp.Cells));
        }

        [Fact]
        public async Task GetFuture_InvalidN_ReturnsBadRequest()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetFuture_InvalidN");
            var controller = CreateController(gameMock.Object, context);

            var result = await controller.GetFuture(Guid.NewGuid(), -1);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetFuture_NotFound_ReturnsNotFound()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetFuture_NotFound");
            var controller = CreateController(gameMock.Object, context);

            var result = await controller.GetFuture(Guid.NewGuid(), 1);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetFuture_ReturnsNthState()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetFuture_ReturnsNthState");
            var controller = CreateController(gameMock.Object, context);

            var repo = new BoardRepository(context);
            var id = await repo.CreateAsync(new bool[][] { new bool[] { true } });

            var nth = new bool[][] { new bool[] { false } };
            gameMock.Setup(g => g.GetNthState(It.IsAny<bool[][]>(), 2)).Returns(nth);

            var result = await controller.GetFuture(id, 2) as OkObjectResult;

            Assert.NotNull(result);
            var resp = result.Value as BoardResponse;
            Assert.NotNull(resp);
            Assert.Equal(id, resp.Id);
            Assert.True(AreEqual(nth, resp.Cells));
        }

        [Fact]
        public async Task GetFinal_NotFound_ReturnsNotFound()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetFinal_NotFound");
            var controller = CreateController(gameMock.Object, context);

            var result = await controller.GetFinal(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetFinal_ReturnsFinalState()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetFinal_ReturnsFinalState");
            var controller = CreateController(gameMock.Object, context);

            var repo = new BoardRepository(context);
            var id = await repo.CreateAsync(new bool[][] { new bool[] { true } });

            var final = new bool[][] { new bool[] { false } };
            gameMock.Setup(g => g.GetFinalState(It.IsAny<bool[][]>(), It.IsAny<int>())).Returns(final);

            var result = await controller.GetFinal(id) as OkObjectResult;

            Assert.NotNull(result);
            var resp = result.Value as BoardResponse;
            Assert.NotNull(resp);
            Assert.Equal(id, resp.Id);
            Assert.True(AreEqual(final, resp.Cells));
        }

        [Fact]
        public async Task GetFinal_CycleDetected_ReturnsBadRequest()
        {
            var gameMock = new Mock<IGameOfLifeService>();
            using var context = CreateInMemoryContext("GetFinal_CycleDetected");
            var controller = CreateController(gameMock.Object, context);

            var repo = new BoardRepository(context);
            var id = await repo.CreateAsync(new bool[][] { new bool[] { true } });
            gameMock.Setup(g => g.GetFinalState(It.IsAny<bool[][]>(), It.IsAny<int>()))
                .Throws(new CycleDetectedException("Cycle detected - no stable state reached."));

            var ex = await Assert.ThrowsAsync<CycleDetectedException>(async () => await controller.GetFinal(id));
            Assert.Contains("Cycle detected", ex.Message);
        }
    }
}
