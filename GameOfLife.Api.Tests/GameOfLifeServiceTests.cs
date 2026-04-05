using Xunit;

namespace GameOfLife.Api.Tests
{
    public class GameOfLifeServiceTests
    {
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
        public void GetNext_Block_IsStable()
        {
            var svc = new GameOfLifeService();

            var block = new bool[][]
            {
                new bool[] { true, true },
                new bool[] { true, true }
            };

            var next = svc.GetNextState(block);

            Assert.True(AreEqual(block, next));
        }

        [Fact]
        public void GetNext_Blinker_Oscillates()
        {
            var svc = new GameOfLifeService();

            var blinker = new bool[][]
            {
                new bool[] { false, false, false },
                new bool[] { true,  true,  true  },
                new bool[] { false, false, false }
            };

            var expected = new bool[][]
            {
                new bool[] { false, true, false },
                new bool[] { false, true, false },
                new bool[] { false, true, false }
            };

            var next = svc.GetNextState(blinker);

            Assert.True(AreEqual(expected, next));
        }

        [Fact]
        public void GetNth_Blinker_TwoSteps_ReturnsOriginal()
        {
            var svc = new GameOfLifeService();

            var blinker = new bool[][]
            {
                new bool[] { false, false, false },
                new bool[] { true,  true,  true  },
                new bool[] { false, false, false }
            };

            var after2 = svc.GetNthState(blinker, 2);

            Assert.True(AreEqual(blinker, after2));
        }

        [Fact]
        public void GetFinal_Block_ReturnsSame()
        {
            var svc = new GameOfLifeService();

            var block = new bool[][]
            {
                new bool[] { true, true },
                new bool[] { true, true }
            };

            var final = svc.GetFinalState(block);

            Assert.True(AreEqual(block, final));
        }

        [Fact]
        public void GetFinal_Blinker_ThrowsCycleDetected()
        {
            var svc = new GameOfLifeService();

            var blinker = new bool[][]
            {
                new bool[] { false, false, false },
                new bool[] { true,  true,  true  },
                new bool[] { false, false, false }
            };

            Assert.Throws<GameOfLife.Core.Exceptions.CycleDetectedException>(() => svc.GetFinalState(blinker));
        }

        [Fact]
        public void GetNth_N_EqualsZero_ReturnsOriginal()
        {
            var svc = new GameOfLifeService();

            var grid = new bool[][]
            {
                new bool[] { true, false },
                new bool[] { false, true }
            };

            var result = svc.GetNthState(grid, 0);

            Assert.True(AreEqual(grid, result));
        }

        [Fact]
        public void GetNth_Negative_ReturnsOriginal()
        {
            var svc = new GameOfLifeService();

            var grid = new bool[][]
            {
                new bool[] { true }
            };

            var result = svc.GetNthState(grid, -5);

            Assert.True(AreEqual(grid, result));
        }

        [Fact]
        public void GetFinal_MaxIterationsZero_ThrowsMaxIterationsReached()
        {
            var svc = new GameOfLifeService();

            var grid = new bool[][]
            {
                new bool[] { true }
            };

            var ex = Assert.Throws<GameOfLife.Core.Exceptions.MaxIterationsExceededException>(() => svc.GetFinalState(grid, 0));
            Assert.Contains("Max iterations reached", ex.Message);
        }

        [Fact]
        public void GetNext_NonRectangular_Throws()
        {
            var svc = new GameOfLifeService();

            var ragged = new bool[][]
            {
                new bool[] { true, false },
                new bool[] { true }
            };

            Assert.Throws<System.IndexOutOfRangeException>(() => svc.GetNextState(ragged));
        }
    }
}
