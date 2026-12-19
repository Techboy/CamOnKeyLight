using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CamOnKeyLight.Core;
using Xunit;

namespace CamOnKeyLight.UiTests
{
    [Collection("Wpf")]
    public class WindowHeightFitTests
    {
        [Fact]
        public void HiddenWindowCanBeSizedBeforeItIsShown()
        {
            RunOnSta(() =>
            {
                Window window = CreateWindow(contentHeight: 420);
                Rect work = new Rect(0, 0, 1200, 1000);
                WindowHeightFit.Apply(window, Header(window), Body(window), work);

                Assert.True(window.Height >= 420, "Fitted height was " + window.Height);
                Assert.True(window.Height <= work.Height, "Fitted height exceeded the work area: " + window.Height);
                window.Close();
            });
        }

        [Fact]
        public void WindowGrowsToShowContentWhenTheWorkAreaIsTallEnough()
        {
            RunOnSta(() =>
            {
                Window window = CreateWindow(contentHeight: 420);
                window.Show();
                window.UpdateLayout();
                Rect work = new Rect(0, 0, 1200, 1000);
                WindowHeightFit.Apply(window, Header(window), Body(window), work);
                window.UpdateLayout();

                Assert.True(window.Height >= 420, "Fitted height was " + window.Height);
                Assert.True(window.Height <= work.Height, "Fitted height exceeded the work area: " + window.Height);
                ScrollViewer scroll = Scroll(window);
                Assert.True(scroll.ScrollableHeight <= 1, "Content still needed a vertical scrollbar: " + scroll.ScrollableHeight);
                window.Close();
            });
        }

        [Fact]
        public void WindowCapsToTheWorkAreaAndStaysScrollableWhenContentIsTaller()
        {
            RunOnSta(() =>
            {
                Window window = CreateWindow(contentHeight: 900);
                window.Show();
                window.UpdateLayout();
                Rect work = new Rect(40, 20, 1000, 500);
                WindowHeightFit.Apply(window, Header(window), Body(window), work);
                window.UpdateLayout();

                double cap = WindowFit.AvailableHeight(work.Height, WindowHeightFit.MarginDip);
                Assert.True(window.Height <= cap + 0.5, "Capped height was " + window.Height + ", cap " + cap);
                Assert.True(window.Height >= window.MinHeight - 0.5);
                Assert.InRange(window.Top, work.Top, work.Bottom);
                Assert.True(window.Top + window.Height <= work.Bottom + 0.5);
                ScrollViewer scroll = Scroll(window);
                Assert.True(scroll.ScrollableHeight > 1, "Capped window should remain scrollable.");
                window.Close();
            });
        }

        private static Window CreateWindow(double contentHeight)
        {
            var header = new Border
            {
                Height = 44,
                Background = Brushes.Black
            };
            var body = new StackPanel();
            body.Children.Add(new Border
            {
                Height = contentHeight,
                Background = Brushes.DimGray
            });
            var scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = body
            };
            var dock = new DockPanel();
            DockPanel.SetDock(header, Dock.Top);
            dock.Children.Add(header);
            dock.Children.Add(scroll);

            return new Window
            {
                Title = "Height fit",
                Width = 780,
                Height = 320,
                MinWidth = 680,
                MinHeight = 200,
                Left = 80,
                Top = 40,
                WindowStartupLocation = WindowStartupLocation.Manual,
                Content = dock,
                Tag = new FitParts(header, body, scroll)
            };
        }

        private static Border Header(Window window) => ((FitParts)window.Tag).Header;
        private static StackPanel Body(Window window) => ((FitParts)window.Tag).Body;
        private static ScrollViewer Scroll(Window window) => ((FitParts)window.Tag).Scroll;

        private static void RunOnSta(Action action)
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                Application? app = Application.Current;
                bool created = false;
                try
                {
                    if (app == null)
                    {
                        app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                        created = true;
                    }

                    action();
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    if (created)
                        app?.Shutdown();
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The window height test did not finish.");
            if (failure != null)
                ExceptionDispatchInfo.Capture(failure).Throw();
        }

        private sealed record FitParts(Border Header, StackPanel Body, ScrollViewer Scroll);
    }
}
