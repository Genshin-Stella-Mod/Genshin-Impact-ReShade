using System.Reflection;
using NLog;
using StellaConfiguration.Forms;
using StellaConfiguration.Properties;
using StellaUtils;

namespace StellaConfiguration;

internal static class Program
{
	private static readonly string AppName = Assembly.GetExecutingAssembly().GetName().Name!;
	private static readonly IniFile Settings = new(AppPaths.SettingsIni);

	internal static Logger Logger = null!;

	[STAThread]
	private static void Main()
	{
		LogManagerHelper.Initialize(Path.Combine(Window.AppPath, "NLog.config"), AppName, Window.AppVersion);
		Logger = LogManagerHelper.GetLogger();

		// Set the correct language
		AppCulture.Apply(Settings, Logger);

		// Init
		ApplicationConfiguration.Initialize();
		Application.ThreadException += (_, e) => Logger.Error(e.Exception);
		AppDomain.CurrentDomain.UnhandledException += (_, e) => Logger.Error((Exception)e.ExceptionObject);

		try
		{
			Application.Run(new Window { Icon = ImageResources.cat });

			Logger.Info("Application.Run(): new Window");
		}
		catch (Exception ex)
		{
			Logger.Error(ex);
			MessageBox.Show(ex.Message, Window.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}
