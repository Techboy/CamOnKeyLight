using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using CamOnKeyLight.Core;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace CamOnKeyLight
{
    /// <summary>
    /// Sizes a window so its content is fully visible when the current
    /// monitor work area is tall enough. There is no saved window geometry.
    /// </summary>
    public static class WindowHeightFit
    {
        public const double MarginDip = WindowFit.DefaultMargin;
        public const double SlackDip = 4;

        public static void Apply(Window window, FrameworkElement header, FrameworkElement body, Rect? workAreaDip = null)
        {
            if (window.WindowState != WindowState.Normal)
                return;

            EnsureLaidOut(window);
            window.UpdateLayout();
            Rect work = workAreaDip ?? WorkAreaDip(window);
            Size chrome = ChromeDip(window);
            double desired = DesiredWindowHeight(window, header, body, chrome);
            double fitted = WindowFit.HeightFor(desired, work.Height, window.MinHeight, MarginDip);
            if (fitted > 0 && fitted < window.MinHeight)
                window.MinHeight = fitted;

            window.Height = fitted;
            window.UpdateLayout();
            if (body.Parent is ScrollViewer scroll && scroll.ScrollableHeight > 0.5)
            {
                double retry = WindowFit.HeightFor(
                    window.Height + scroll.ScrollableHeight + SlackDip,
                    work.Height,
                    window.MinHeight,
                    MarginDip);
                if (retry > window.Height)
                    window.Height = retry;
            }

            KeepOnWorkArea(window, work);
        }

        public static void KeepOnWorkArea(Window window, Rect? workAreaDip = null)
        {
            if (double.IsNaN(window.Left) || double.IsNaN(window.Top))
                return;

            Rect work = workAreaDip ?? WorkAreaDip(window);
            window.Left = WindowFit.ClampOrigin(window.Left, window.Width, work.Left, work.Width);
            window.Top = WindowFit.ClampOrigin(window.Top, window.Height, work.Top, work.Height);
        }

        public static Rect WorkAreaDip(Window window)
        {
            IntPtr hwnd = new WindowInteropHelper(window).Handle;
            Drawing.Rectangle workPx;
            if (hwnd != IntPtr.Zero)
                workPx = Forms.Screen.FromHandle(hwnd).WorkingArea;
            else
                workPx = Forms.Screen.PrimaryScreen?.WorkingArea
                    ?? new Drawing.Rectangle(0, 0, (int)SystemParameters.WorkArea.Width, (int)SystemParameters.WorkArea.Height);

            Point topLeft = DeviceToDip(window, new Point(workPx.Left, workPx.Top));
            Point bottomRight = DeviceToDip(window, new Point(workPx.Right, workPx.Bottom));
            return new Rect(topLeft, bottomRight);
        }

        private static void EnsureLaidOut(Window window)
        {
            if (window.IsVisible || window.Content is not FrameworkElement content)
                return;

            double width = window.ActualWidth > 1 ? window.ActualWidth : window.Width;
            if (double.IsNaN(width) || width <= 1)
                width = window.MinWidth > 0 ? window.MinWidth : 780;

            // Window.Measure cannot take an infinite height. WPF FailFast's in
            // GetWindowMinMax. Measure the content, which can take that constraint.
            content.Measure(new Size(width, double.PositiveInfinity));
            double height = content.DesiredSize.Height > 1 ? content.DesiredSize.Height : Math.Max(window.MinHeight, 1);
            content.Arrange(new Rect(0, 0, width, height));
            content.UpdateLayout();
        }

        private static double DesiredWindowHeight(Window window, FrameworkElement header, FrameworkElement body, Size chrome)
        {
            ScrollViewer? scroll = body.Parent as ScrollViewer;
            if (header.ActualHeight > 1 && body.ActualHeight > 1)
            {
                double chromeHeight = chrome.Height;
                if (window.IsVisible && window.Content is FrameworkElement client && client.ActualHeight > 1 && window.ActualHeight > 1)
                    chromeHeight = Math.Max(0, window.ActualHeight - client.ActualHeight);

                double laidOut = chromeHeight
                    + header.ActualHeight + header.Margin.Top + header.Margin.Bottom
                    + body.ActualHeight + body.Margin.Top + body.Margin.Bottom
                    + SlackDip;

                if (scroll != null && scroll.ScrollableHeight > 0 && window.ActualHeight > 1)
                    laidOut = Math.Max(laidOut, window.ActualHeight + scroll.ScrollableHeight + SlackDip);

                return laidOut;
            }

            double clientWidth = ClientWidthDip(window, chrome);
            header.Measure(new Size(clientWidth, double.PositiveInfinity));
            body.Measure(new Size(clientWidth, double.PositiveInfinity));
            double measured = chrome.Height + header.DesiredSize.Height + body.DesiredSize.Height + SlackDip;
            window.UpdateLayout();
            return measured;
        }

        private static double ClientWidthDip(Window window, Size chrome)
        {
            double width = window.ActualWidth > 1 ? window.ActualWidth : window.Width;
            if (double.IsNaN(width) || width <= 1)
                width = window.MinWidth > 0 ? window.MinWidth : 780;

            double client = width - chrome.Width;
            return client > 1 ? client : width;
        }

        private static Size ChromeDip(Window window)
        {
            IntPtr hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd != IntPtr.Zero
                && GetWindowRect(hwnd, out RECT frame)
                && GetClientRect(hwnd, out RECT client))
            {
                int frameWidth = frame.Right - frame.Left;
                int frameHeight = frame.Bottom - frame.Top;
                int clientWidth = client.Right - client.Left;
                int clientHeight = client.Bottom - client.Top;
                if (frameWidth > 0 && frameHeight > 0 && clientWidth > 0 && clientHeight > 0)
                {
                    Point chrome = DeviceToDip(window, new Point(frameWidth - clientWidth, frameHeight - clientHeight));
                    Point origin = DeviceToDip(window, new Point(0, 0));
                    return new Size(Math.Max(0, chrome.X - origin.X), Math.Max(0, chrome.Y - origin.Y));
                }
            }

            double borderX = SystemParameters.ResizeFrameVerticalBorderWidth + SystemParameters.FixedFrameVerticalBorderWidth;
            double borderY = SystemParameters.ResizeFrameHorizontalBorderHeight + SystemParameters.FixedFrameHorizontalBorderHeight;
            return new Size(Math.Max(0, borderX * 2), Math.Max(0, SystemParameters.WindowCaptionHeight + borderY * 2));
        }

        private static Point DeviceToDip(Window window, Point device)
        {
            if (PresentationSource.FromVisual(window)?.CompositionTarget is CompositionTarget target)
                return target.TransformFromDevice.Transform(device);

            DpiScale dpi = VisualTreeHelper.GetDpi(window);
            double scaleX = dpi.DpiScaleX > 0 ? dpi.DpiScaleX : 1;
            double scaleY = dpi.DpiScaleY > 0 ? dpi.DpiScaleY : 1;
            return new Point(device.X / scaleX, device.Y / scaleY);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
    }
}
