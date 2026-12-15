/*
 * Copyright (C) [2026] [Kevin Stanislawski]]
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using System;
using System.Threading;
using System.Windows;

namespace ProperDim;

public partial class App : Application
{
	private static Mutex _mutex;
	private MainWindow _mainWindow;

	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);
		EventManager.RegisterClassHandler(typeof(System.Windows.Controls.CheckBox), System.Windows.UIElement.PreviewKeyDownEvent, new System.Windows.Input.KeyEventHandler(GlobalCheckBox_PreviewKeyDown));
		EventManager.RegisterClassHandler(typeof(System.Windows.Documents.Hyperlink), System.Windows.ContentElement.PreviewKeyDownEvent, new System.Windows.Input.KeyEventHandler(GlobalHyperlink_PreviewKeyDown));

		AppDomain.CurrentDomain.UnhandledException += (s, args) =>
		{
			LogCrash(args.ExceptionObject as Exception);
			EmergencyReset();
		};
		this.DispatcherUnhandledException += (s, args) =>
		{
			if (args.Exception is InvalidOperationException && args.Exception.Message.Contains("UpdateToolTip"))
			{
				args.Handled = true;
				return;
			}

			// Prevent WPF from panic-shutting down during a DWM crash or GPU driver restart
			if (args.Exception is System.Runtime.InteropServices.COMException comEx)
			{
				// 0x88980406: UCEERR_RENDERTHREADFAILURE
				// 0x80263001: Desktop composition is disabled (DWM_E_COMPOSITIONDISABLED)
				// 0x88980096: D3DERR_NOTAVAILABLE
				if (comEx.ErrorCode == unchecked((int)0x88980406) ||
					comEx.ErrorCode == unchecked((int)0x80263001) ||
					comEx.ErrorCode == unchecked((int)0x88980096))
				{
					args.Handled = true;
					return; // WPF will automatically recreate the render target when DWM returns
				}
				LogCrash(comEx, isNative: true);
			}
			else
			{
				LogCrash(args.Exception);
			}

			EmergencyReset();
		};

		try
		{

			// --- HEADLESS UNINSTALLER RESET (INNO SETUP) ---
			bool isReset = false;
			if (e.Args != null)
			{
				foreach (string arg in e.Args)
				{
					if (arg.Contains("reset", StringComparison.OrdinalIgnoreCase))
					{
						isReset = true;
						break;
					}
				}
			}

			if (isReset)
			{
				PerformSynchronousReset();
				// Immediately self-terminate to release the Inno Setup lock
				Environment.Exit(0);
				return;
			}

			// 1. Singleton Check
			_mutex = new(true, "ProperDim_Unique_Mutex", out bool createdNew);
			if (!createdNew)
			{
				Environment.Exit(0);
				return;
			}

			// 2. Load Settings
			ConfigManager.Load();

			// 3. Initialize the Brain (Invisible Controller)
			_mainWindow = new MainWindow();
			_mainWindow.Show();

			// 4. Show the UI if configured
			if (ConfigManager.Settings.ShowOnStartup)
			{
				ControlPanel controlPanel = new(_mainWindow);
				controlPanel.ShowControlPanel();
			}

			// 5. Check for updates on startup and every 24 hours (non-MSIX builds only)
			if (!NativeMethods.IsRunningAsMsix())
			{
				UpdateChecker.Start();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Startup Error: {ex.Message}");
			Application.Current.Shutdown();
		}
	}

	protected override void OnExit(ExitEventArgs e)
	{
		UpdateChecker.Stop();
		if (_mutex != null)
		{
			try { _mutex.ReleaseMutex(); } catch { }
			_mutex.Dispose();
		}
		base.OnExit(e);
	}

	protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
	{
		base.OnSessionEnding(e);
		EmergencyReset();
		Environment.Exit(0);
	}

	private static void LogCrash(Exception ex, bool isNative = false)
	{
		if (ex == null) return;
		try
		{
			string basePath = NativeMethods.IsRunningAsMsix()
				? global::Windows.Storage.ApplicationData.Current.LocalFolder.Path
				: System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ProperDim");

			string exeDirectory = System.IO.Path.GetDirectoryName(Environment.ProcessPath) ?? AppDomain.CurrentDomain.BaseDirectory;

			if (!NativeMethods.IsRunningAsMsix())
			{
				try
				{
					string testFile = System.IO.Path.Combine(exeDirectory, ".write_test");
					System.IO.File.WriteAllText(testFile, string.Empty);
					System.IO.File.Delete(testFile);
					basePath = exeDirectory;
				}
				catch { }
			}

			if (isNative)
			{
				string logPath = System.IO.Path.Combine(basePath, "NativeLogs.txt");
				System.IO.Directory.CreateDirectory(basePath);
				System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex.Message}\n{ex.StackTrace}\n\n");
			}
			else
			{
				string crashDir = System.IO.Path.Combine(basePath, "CrashLogs");
				System.IO.Directory.CreateDirectory(crashDir);
				string logPath = System.IO.Path.Combine(crashDir, $"Crash_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
				System.IO.File.WriteAllText(logPath, ex.ToString());
			}
		}
		catch { }
	}

	private void EmergencyReset()
	{
		try
		{
			_mainWindow?.ShutdownApp();
		}
		catch { }
	}

	private static void PerformSynchronousReset()
	{
		try
		{
			using var gamma = new HardwareGammaService();
			gamma.SetGlobalMagnification(1.0);
			NativeMethods.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate (IntPtr hMonitor, IntPtr hdcMonitor, ref RectStruct lprcMonitor, IntPtr dwData)
			{
				MONITORINFOEX mi = new() { cbSize = System.Runtime.InteropServices.Marshal.SizeOf<MONITORINFOEX>() };
				if (NativeMethods.GetMonitorInfo(hMonitor, ref mi))
				{
					gamma.SetTargetGamma(mi.szDevice, 1.0);
				}
				return true;
			}, IntPtr.Zero);
		}
		catch { }
	}

	private void GlobalCheckBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (e.Key == System.Windows.Input.Key.Enter && sender is System.Windows.Controls.CheckBox checkBox)
		{
			checkBox.IsChecked = !checkBox.IsChecked;
			e.Handled = true;
		}
	}

	private void GlobalHyperlink_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if ((e.Key == System.Windows.Input.Key.Enter || e.Key == System.Windows.Input.Key.Space) && sender is System.Windows.Documents.Hyperlink hyperlink)
		{
			hyperlink.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Documents.Hyperlink.ClickEvent));
			e.Handled = true;
		}
	}
}