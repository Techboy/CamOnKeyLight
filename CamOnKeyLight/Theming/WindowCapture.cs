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
            Write(Render(visual), path);
        }

        public static void SaveAnchored(Window window, FrameworkElement popup, string path)
        {
            window.UpdateLayout();
            popup.UpdateLayout();
            BitmapSource windowBitmap = Render(window);
            BitmapSource popupBitmap = Render(popup);

            // PointToScreen is device pixels. The bitmaps are one pixel per DIP.
            // Divide by this monitor's scale so a 150% display still lands the
            // menu on the button. Both visuals share the button's monitor.
            Point windowPx = window.PointToScreen(new Point(0, 0));
            Point popupPx = popup.PointToScreen(new Point(0, 0));
            (double scaleX, double scaleY) = DeviceScale(window);
            int x = (int)Math.Round((popupPx.X - windowPx.X) / scaleX);
            int y = (int)Math.Round((popupPx.Y - windowPx.Y) / scaleY);

            int originX = Math.Min(0, x);
            int originY = Math.Min(0, y);
            int width = Math.Max(windowBitmap.PixelWidth, x + popupBitmap.PixelWidth) - originX;
            int height = Math.Max(windowBitmap.PixelHeight, y + popupBitmap.PixelHeight) - originY;

            DrawingVisual visual = new DrawingVisual();
            using (DrawingContext context = visual.RenderOpen())
            {
                context.DrawImage(windowBitmap, new Rect(-originX, -originY, windowBitmap.PixelWidth, windowBitmap.PixelHeight));
                context.DrawImage(popupBitmap, new Rect(x - originX, y - originY, popupBitmap.PixelWidth, popupBitmap.PixelHeight));
            }

            RenderTargetBitmap composed = new RenderTargetBitmap(Math.Max(1, width), Math.Max(1, height), 96, 96, PixelFormats.Pbgra32);
            composed.Render(visual);
            Write(composed, path);
        }

        private static BitmapSource Render(Visual visual)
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
            return bitmap;
        }

        private static (double X, double Y) DeviceScale(Visual visual)
        {
            if (PresentationSource.FromVisual(visual)?.CompositionTarget is CompositionTarget target)
            {
                Matrix matrix = target.TransformToDevice;
                if (matrix.M11 > 0 && matrix.M22 > 0)
                    return (matrix.M11, matrix.M22);
            }

            return (1, 1);
        }

        private static void Write(BitmapSource bitmap, string path)
        {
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
