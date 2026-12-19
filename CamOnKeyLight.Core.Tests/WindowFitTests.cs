using CamOnKeyLight.Core;

namespace CamOnKeyLight.Core.Tests
{
    public class WindowFitTests
    {
        [Theory]
        [InlineData(900, 1000, 560, 16, 900)]
        [InlineData(1000, 1000, 560, 16, 1000)]
        [InlineData(400, 1000, 560, 16, 560)]
        [InlineData(1100, 1000, 560, 16, 984)]
        [InlineData(900, 500, 560, 16, 484)]
        [InlineData(900, 0, 560, 16, 900)]
        [InlineData(900, 20, 560, 16, 4)]
        public void HeightFitsContentOrCapsToTheWorkArea(
            double contentHeight,
            double workAreaHeight,
            double minHeight,
            double margin,
            double expected)
        {
            Assert.Equal(expected, WindowFit.HeightFor(contentHeight, workAreaHeight, minHeight, margin));
        }

        [Theory]
        [InlineData(1000, 16, 984)]
        [InlineData(20, 16, 4)]
        [InlineData(16, 16, 16)]
        [InlineData(0, 16, 0)]
        public void AvailableHeightLeavesAMarginWhenPossible(double workAreaHeight, double margin, double expected)
        {
            Assert.Equal(expected, WindowFit.AvailableHeight(workAreaHeight, margin));
        }

        [Theory]
        [InlineData(100, 200, 0, 800, 100)]
        [InlineData(-20, 200, 0, 800, 0)]
        [InlineData(700, 200, 0, 800, 600)]
        [InlineData(50, 900, 0, 800, 0)]
        [InlineData(40, 200, -100, 800, 40)]
        public void ClampOriginKeepsTheWindowInsideTheWorkArea(
            double origin,
            double size,
            double workOrigin,
            double workSize,
            double expected)
        {
            Assert.Equal(expected, WindowFit.ClampOrigin(origin, size, workOrigin, workSize));
        }
    }
}
