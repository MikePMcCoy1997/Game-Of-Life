using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfLife.Api.Models.Dtos.Responses
{
    // BoardResponse.cs
    public class BoardResponse
    {
        public Guid Id { get; set; }
        public bool[][] Cells { get; set; }
    }
}
