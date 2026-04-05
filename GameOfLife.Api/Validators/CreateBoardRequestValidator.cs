using FluentValidation;
using GameOfLife.Api.Models.Dtos.Requests;

namespace GameOfLife.Api.Validators
{
    public class CreateBoardRequestValidator : AbstractValidator<CreateBoardRequest>
    {
        public CreateBoardRequestValidator()
        {
            RuleFor(x => x.Cells)
                .NotNull().WithMessage("Cells are required.")
                .Must(c => c.Length > 0).WithMessage("Cells must contain at least one row.")
                .Must(IsRectangular).WithMessage("Board must be rectangular (all rows same length).")
                .Must(c => c.Length <= 100).WithMessage("Board has too many rows (max 100).");

            RuleForEach(x => x.Cells)
                .Must(row => row != null && row.Length <= 100)
                .WithMessage("Each row must be non-null and at most 100 columns.");
        }

        private bool IsRectangular(bool[][] cells)
        {
            if (cells == null || cells.Length == 0) return false;
            int len = cells[0]?.Length ?? -1;
            if (len < 0) return false;
            for (int i = 1; i < cells.Length; i++)
            {
                if (cells[i] == null || cells[i].Length != len) return false;
            }
            return true;
        }
    }
}
