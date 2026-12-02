using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CamOnKeyLight
{
    internal static class WindowCapture
    {
        public static void Save(Window window, string path)
        {
            SaveVisual(window, path);
        }

        public static void SaveVisual(Visual visual, string path)
        {
            double width;
            double height;
            if (visual is FrameworkElement element)
            {
                element.UpdateLayout();
                width = element.ActualWidth;
                height = element.ActualHeight;
                if (width < 2 || height < 2)
                {
                    element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    element.Arrange(new Rect(element.DesiredSize));
                    element.UpdateLayout();
                    width = element.ActualWidth > 2 ? element.ActualWidth : element.DesiredSize.Width;
                    height = element.ActualHeight > 2 ? element.ActualHeight : element.DesiredSize.Height;
                }
            }
            else
            {
                throw new InvalidOperationException("The menu has no size.");
            }

            if (width < 2 || height < 2)
                throw new InvalidOperationException("The window has no size.");

            int pixelsWide = Math.Max(1, (int)Math.Round(width));
            int pixelsHigh = Math.Max(1, (int)Math.Round(height));
            RenderTargetBitmap bitmap = new RenderTargetBitmap(pixelsWide, pixelsHigh, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            using FileStream stream = File.Create(path);
            encoder.Save(stream);
        }
    }
}
