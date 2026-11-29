using System.Reflection;
using InfoBeforeStart.Forms;
using InfoBeforeStart.Properties;
using NLog;
using StellaUtils;

namespace InfoBeforeStart;

internal static class Program
{
	// App
	private static readonly string AppName = Assembly.GetExecutingAssembly().GetName().Name!;
	private static readonly string AppVersion = Assembly.GetExecutingAssembly().GetName().Version!.ToString();
	private static readonly string? AppPath = AppDomain.CurrentDomain.BaseDirectory;

	// Other
	private static readonly IniFile Settings = new(AppPaths.SettingsIni);

	// Logger
	private static Logger _logger = null!;

	[STAThread]
	private static void Main()
	{
		// Prepare NLog
		LogManagerHelper.Initialize(Path.Combine(AppPath!, "NLog.config"), AppName, AppVersion);
		_logger = LogManagerHelper.GetLogger();

		// Set the correct language
		AppCulture.Apply(Settings, _logger);

		ApplicationConfiguration.Initialize();
		Application.ThreadException += (_, e) => _logger.Error(e.Exception);
		AppDomain.CurrentDomain.UnhandledException += (_, e) => _logger.Error((Exception)e.ExceptionObject);

		try
		{
			Application.Run(new MainForm());

			_logger.Info("Application.Run(): new MainWindow");
		}
		catch (Exception ex)
		{
			_logger.Error(ex);

			MessageBox.Show(ex.Message, Resources.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}
