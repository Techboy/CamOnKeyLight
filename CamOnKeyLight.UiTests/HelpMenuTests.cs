using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Xunit;

namespace CamOnKeyLight.UiTests
{
    [Collection("Wpf")]
    public class HelpMenuTests
    {
        [Fact]
        public void HelpMenuOpensAndEachItemRaisesClick()
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    Run();
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The Help menu test did not finish.");
            if (failure != null)
                ExceptionDispatchInfo.Capture(failure).Throw();
        }

        private static void Run()
        {
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            try
            {
                app.Resources.MergedDictionaries.Add(Colours());
                app.Resources.MergedDictionaries.Add(new ResourceDictionary
                {
                    Source = new Uri("pack://application:,,,/CamOnKeyLight;component/Themes/Controls.xaml", UriKind.Absolute)
                });

                var clicked = new List<string>();
                var menu = new ContextMenu { Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom };
                foreach (string header in new[]
                {
                    "_Documentation",
                    "_Report an issue",
                    "Release _notes",
                    "_GitHub project",
                    "_Elgato website"
                })
                {
                    var item = new MenuItem { Header = header };
                    item.Click += (_, _) => clicked.Add(header);
                    menu.Items.Add(item);
                }

                menu.Items.Add(new Separator());
                var about = new MenuItem { Header = "_About Cam On Key Light" };
                about.Click += (_, _) => clicked.Add("_About Cam On Key Light");
                menu.Items.Add(about);

                var button = new Button
                {
                    Content = "Help",
                    ContextMenu = menu,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(24, 16, 0, 0)
                };
                var window = new Window
                {
                    Width = 640,
                    Height = 420,
                    Content = button,
                    WindowStartupLocation = WindowStartupLocation.Manual,
                    Left = 220,
                    Top = 160
                };
                window.Show();
                window.UpdateLayout();
                Assert.True(button.ActualWidth > 2 && button.ActualHeight > 2);
                MenuPlacement.Open(button);
                var frame = new DispatcherFrame();
                Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => frame.Continue = false));
                Dispatcher.PushFrame(frame);

                Assert.True(menu.IsOpen);
                // PointToScreen is device pixels on the virtual screen. Comparing the
                // two results stays valid when DPI is not 96 and when this monitor's
                // origin is negative (a screen to the left of the primary).
                Point anchor = button.PointToScreen(new Point(0, button.ActualHeight));
                Point menuAt = menu.PointToScreen(new Point(0, 0));
                const double slack = 6;
                Assert.InRange(menuAt.X, anchor.X - slack, anchor.X + slack);
                Assert.InRange(menuAt.Y, anchor.Y - slack, anchor.Y + slack);
                Assert.Equal(6, menu.Items.OfType<MenuItem>().Count());
                Separator separator = Assert.Single(menu.Items.OfType<Separator>());
                Assert.True(separator.Style == null || separator.Style.TargetType == typeof(Separator));
                foreach (MenuItem item in menu.Items.OfType<MenuItem>())
                {
                    Assert.False(item.Template.FindName("PART_Popup", item) is System.Windows.Controls.Primitives.Popup, item.Header?.ToString());
                    item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent, item));
                }

                Assert.Equal(new[]
                {
                    "_Documentation",
                    "_Report an issue",
                    "Release _notes",
                    "_GitHub project",
                    "_Elgato website",
                    "_About Cam On Key Light"
                }, clicked);
                window.Close();
            }
            finally
            {
                app.Shutdown();
            }
        }

        private static ResourceDictionary Colours()
        {
            var colours = new ResourceDictionary();
            void Add(string key, byte r, byte g, byte b) => colours[key] = new SolidColorBrush(Color.FromRgb(r, g, b));
            Add("WindowBackgroundBrush", 0x16, 0x16, 0x1B);
            Add("TextBrush", 0xF4, 0xF1, 0xEA);
            Add("MutedBrush", 0xB7, 0xB3, 0xAB);
            Add("CardBrush", 0x1E, 0x1E, 0x25);
            Add("InputBrush", 0x14, 0x14, 0x18);
            Add("InputTextBrush", 0xF4, 0xF1, 0xEA);
            Add("ButtonBrush", 0x23, 0x23, 0x2A);
            Add("ButtonTextBrush", 0xF4, 0xF1, 0xEA);
            Add("BorderBrush", 0x3A, 0x3A, 0x44);
            Add("AccentBrush", 0xF5, 0xB9, 0x42);
            Add("AccentTextBrush", 0x1A, 0x14, 0x08);
            Add("LinkBrush", 0xF5, 0xB9, 0x42);
            Add("StatusOnBrush", 0x5D, 0xCA, 0xA5);
            Add("StatusOffBrush", 0xFF, 0xB4, 0xAB);
            Add("ErrorBrush", 0xFF, 0xB4, 0xAB);
            Add("MenuBrush", 0x14, 0x14, 0x18);
            Add("MenuTextBrush", 0xF4, 0xF1, 0xEA);
            Add("HighlightBrush", 0xF5, 0xB9, 0x42);
            Add("HighlightTextBrush", 0x1A, 0x14, 0x08);
            Add("PillOnBrush", 0x1A, 0x3A, 0x32);
            Add("PillOffBrush", 0x2A, 0x2A, 0x32);
            Add("PillAutoBrush", 0x3A, 0x30, 0x18);
            Add("NavSelectedBrush", 0x3A, 0x30, 0x18);
            Add("PillOnTextBrush", 0x5D, 0xCA, 0xA5);
            Add("PillOffTextBrush", 0xB7, 0xB3, 0xAB);
            Add("PillAutoTextBrush", 0xF5, 0xB9, 0x42);
            return colours;
        }
    }
}
