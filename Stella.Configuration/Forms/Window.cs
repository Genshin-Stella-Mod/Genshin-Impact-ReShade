using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using CliWrap;
using CliWrap.Buffered;
using StellaConfiguration.Properties;
using StellaConfiguration.Scripts;
using StellaUtils;

namespace StellaConfiguration.Forms;

internal partial class Window : Form
{
	internal static readonly string? AppName = Assembly.GetExecutingAssembly().GetName().Name;
	internal static readonly string AppVersion = Assembly.GetExecutingAssembly().GetName().Version!.ToString();
	internal static readonly string AppPath = AppDomain.CurrentDomain.BaseDirectory;

	private static readonly string Terminal = Path.Combine(AppPath, "data", "dependencies", "windows-terminal", "wt.exe");
	private static IniFile _prepareIni = null!;

	private static int _downloadOrUpdateShaders;
	private static int _updateReShadeConfig;
	private static int _deleteReShadeCache;

	internal Window()
	{
		InitializeComponent();
		_prepareIni = new IniFile(AppPaths.PrepareIni);
	}

	private void Main_Load(object sender, EventArgs e)
	{
		// Resources
		bool foundResources = CheckData.ResourcesPath();
		if (!foundResources)
		{
			checkBox7.Checked = true;
			checkBox7.Enabled = false;
		}
		else
		{
			bool stellaModPlusSubscriber = CheckData.IsAStellaPlusSubscriber();
			if (stellaModPlusSubscriber && foundResources)
			{
				checkBox7.Checked = false;
				checkBox7.Enabled = false;
			}
			else
			{
				checkBox7.Checked = _prepareIni.ReadInt("PrepareStella", "DownloadOrUpdateShaders", 1) != 0;
			}
		}

		checkBox4.Checked = _prepareIni.ReadInt("PrepareStella", "UpdateReShadeConfig", 1) != 0;
		checkBox6.Checked = _prepareIni.ReadInt("PrepareStella", "DeleteReShadeCache", 1) != 0;

		SaveIniData();
	}

	private void Main_FormClosing(object sender, FormClosingEventArgs e)
	{
		SaveIniData();
	}

	private void DownloadOrUpdateShaders(object sender, EventArgs e)
	{
		bool foundResources = CheckData.ResourcesPath();
		if (!foundResources && !checkBox7.Checked)
		{
			checkBox7.Checked = true;
			Program.Logger.Error($"The Stella Mod resources was not found: {foundResources}");

			MessageBox.Show(Resources.TheStellaResourcesDirWasNotFoundOnYourPC, AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		_downloadOrUpdateShaders = checkBox7.Checked ? 1 : 0;
	}

	private void UpdateReShadeConfig_CheckedChanged(object sender, EventArgs e)
	{
		_updateReShadeConfig = checkBox4.Checked ? 1 : 0;
	}

	private void DeleteReShadeCache_CheckedChanged(object sender, EventArgs e)
	{
		_deleteReShadeCache = checkBox6.Checked ? 1 : 0;
	}

	private static void SaveIniData()
	{
		_prepareIni.WriteInt("PrepareStella", "DownloadOrUpdateShaders", _downloadOrUpdateShaders);
		_prepareIni.WriteInt("PrepareStella", "UpdateReShadeConfig", _updateReShadeConfig);
		_prepareIni.WriteInt("PrepareStella", "DeleteReShadeCache", _deleteReShadeCache);

		Program.Logger.Info("Saved ini config");
	}

	private async void LetsGo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		SaveIniData();

		string prepareStellaExe = Path.Combine(AppPath, "Prepare Stella Mod.exe");
		string[] requiredFiles = AppEnvironment.IsPackaged ? [prepareStellaExe] : [prepareStellaExe, Terminal];
		foreach (string file in requiredFiles)
		{
			if (!File.Exists(file))
			{
				Program.Logger.Error($"File {file} was not found");
				MessageBox.Show(string.Format(Resources.RequiredFile_WasNotFound, file), AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
		}

		// Windows Terminal runs outside the package and cannot start package files.
		if (AppEnvironment.IsPackaged)
		{
			try
			{
				Process.Start(new ProcessStartInfo(prepareStellaExe) { UseShellExecute = true, Verb = "runas", WorkingDirectory = AppPath })?.Dispose();
			}
			catch (Win32Exception ex)
			{
				Program.Logger.Error(ex, "Cannot start Prepare Stella Mod as administrator");
				MessageBox.Show(ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
		}
		else
			await Cli.Wrap(Terminal)
				.WithArguments([prepareStellaExe])
				.ExecuteBufferedAsync();

		Application.Exit();
	}
}
