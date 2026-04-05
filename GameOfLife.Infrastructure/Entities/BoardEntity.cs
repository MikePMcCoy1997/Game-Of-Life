using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfLife.Infrastructure.Entities
{
    // GameOfLife.Infrastructure/Entities/BoardEntity.cs
    public class BoardEntity
    {
        public Guid Id { get; set; }

        // Store as JSON
        public string StateJson { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
