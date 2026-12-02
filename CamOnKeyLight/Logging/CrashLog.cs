using CamOnKeyLight.Core;

namespace CamOnKeyLight
{
    internal static class CrashLog
    {
        private static readonly object Gate = new object();

        public static void Write(Exception exception)
        {
            try
            {
                string directory = Path.Combine(
                    SettingsLocations.DataDirectory(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)),
                    "logs");
                Directory.CreateDirectory(directory);
                string entry = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
                    + Environment.NewLine
                    + exception
                    + Environment.NewLine
                    + Environment.NewLine;
                lock (Gate)
                {
                    File.AppendAllText(Path.Combine(directory, "crash.log"), entry);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }

        public static void Register()
        {
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception exception)
                    Write(exception);
            };
            TaskScheduler.UnobservedTaskException += (_, args) => Write(args.Exception);
            System.Windows.Forms.Application.ThreadException += (_, args) => Write(args.Exception);
            if (System.Windows.Application.Current != null)
                System.Windows.Application.Current.DispatcherUnhandledException += (_, args) => Write(args.Exception);
        }
    }
}
