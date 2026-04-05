using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfLife.Api.Models.Dtos.Requests
{
    // CreateBoardRequest.cs
    using System.ComponentModel.DataAnnotations;

    public class CreateBoardRequest
    {
        [Required]
        public bool[][] Cells { get; set; }

        // Optional: Validate rectangularity and reasonable size
        public bool IsRectangular()
        {
            if (Cells == null || Cells.Length == 0) return false;
            int len = Cells[0].Length;
            for (int i = 1; i < Cells.Length; i++)
            {
                if (Cells[i].Length != len) return false;
            }
            return true;
        }
    }
}
