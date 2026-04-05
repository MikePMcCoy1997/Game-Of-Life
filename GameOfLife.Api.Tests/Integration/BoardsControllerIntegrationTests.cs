using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using GameOfLife.Api;
using GameOfLife.Api.Models.Dtos.Requests;

namespace GameOfLife.Api.Tests.Integration
{
    public class BoardsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public BoardsControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CreateBoard_And_GetNext_Integration()
        {
            var client = _factory.CreateClient();

            var req = new CreateBoardRequest
            {
                Cells = new bool[][]
                {
                    new bool[] { true, false },
                    new bool[] { false, true }
                }
            };

            var createResp = await client.PostAsJsonAsync("/api/boards", req);
            createResp.EnsureSuccessStatusCode();

            var created = await createResp.Content.ReadFromJsonAsync<GameOfLife.Api.Models.Dtos.Responses.BoardResponse>();
            Assert.NotNull(created);
            Assert.NotEqual(System.Guid.Empty, created.Id);

            var id = created.Id;

            var nextResp = await client.GetAsync($"/api/boards/{id}/next");
            Assert.Equal(HttpStatusCode.OK, nextResp.StatusCode);
        }
    }
}
