using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Microsoft.Win32;
using Tet9EVe2hjLaMPCwnR;
using h7TGI2V2DxS0jVUq1r;

namespace IPTV_Checker_2._0;

public partial class SettingsWindow : Window, IComponentConnector
{
	private RegistryStore bISmOqRLj;

	internal TextBox txt_userAgent;

	internal Button btn_default;

	internal TextBox txt_VLC_Location;

	internal Button btn_VLC_Location;

	internal ComboBox combo_timeout;

	internal ComboBox combo_tries;

	internal ComboBox combo_threads;

	internal Button btn_save_settings;

	private bool mqxWk6R5D;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SettingsWindow()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 0;
		int num = ((!ThQWAffL2WsfFYlkyt()) ? 1 : 4);
		while (true)
		{
			switch (num)
			{
			case 2:
				base._002Ector();
				InitializeComponent();
				txt_userAgent.Text = bISmOqRLj.UserAgent;
				goto default;
			default:
				txt_VLC_Location.Text = (string)kOtnK6niuAH1Gkxx2v(bISmOqRLj.Vlc_Location);
				combo_timeout.SelectedValue = bISmOqRLj.Timeout;
				num = 5;
				break;
			case 6:
				bISmOqRLj = new RegistryStore();
				num = 2;
				if (0 == 0)
				{
					break;
				}
				goto case 5;
			case 5:
				cRujvvRSId6Y7H7g35(combo_tries, bISmOqRLj.NumTries);
				combo_threads.SelectedValue = bISmOqRLj.NumThreads;
				num = 7;
				break;
			case 0:
			case 4:
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				num = 6;
				break;
			case 7:
				return;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cfvGH6VrK(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		txt_userAgent.Text = odxtI4JlJJrScg7Mtm.AkUehurNQF(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KvlIe3039(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		V66Eoqd7mDtvPQYGk6();
		int num;
		if (ThQWAffL2WsfFYlkyt())
		{
			num = 5;
			if (!ThQWAffL2WsfFYlkyt())
			{
				goto IL_002e;
			}
		}
		else
		{
			num = 3;
			if (1 == 0)
			{
				goto IL_0098;
			}
		}
		goto IL_0055;
		IL_00b9:
		OpenFileDialog openFileDialog = default;
		txt_VLC_Location.Text = openFileDialog.FileName;
		num = 6;
		goto IL_0055;
		IL_0098:
		openFileDialog.Filter = odxtI4JlJJrScg7Mtm.AkUehurNQF(522);
		openFileDialog.ShowDialog();
		num = 4;
		goto IL_0055;
		IL_002e:
		if (openFileDialog.FileName != string.Empty)
		{
			goto IL_00b9;
		}
		return;
		IL_0055:
		while (true)
		{
			switch (num)
			{
			case 4:
				break;
			default:
				num = 2;
				continue;
			case 0:
			case 5:
				openFileDialog = new OpenFileDialog();
				goto IL_0098;
			case 1:
			case 3:
				goto IL_0098;
			case 2:
				goto IL_00b9;
			case 6:
				return;
			}
			break;
		}
		goto IL_002e;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void EGgdBcOcE(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 3;
		if (1 == 0)
		{
			goto IL_001a;
		}
		goto IL_00e0;
		IL_00e0:
		while (true)
		{
			switch (num)
			{
			case 3:
				break;
			case 0:
				goto IL_0051;
			case 2:
			case 4:
				goto IL_0063;
			default:
				num = 0;
				continue;
			case 1:
			case 5:
				bISmOqRLj.Vlc_Location = txt_VLC_Location.Text.Trim();
				goto IL_0063;
			case 6:
				return;
			}
			break;
		}
		goto IL_001a;
		IL_0063:
		bISmOqRLj.NumTries = int.Parse(combo_tries.SelectedValue.ToString());
		bISmOqRLj.Timeout = int.Parse(combo_timeout.SelectedValue.ToString());
		bISmOqRLj.NumThreads = int.Parse(combo_threads.SelectedValue.ToString());
		bISmOqRLj.SaveToRegistry();
		goto IL_0051;
		IL_0051:
		Close();
		num = 6;
		if (false)
		{
			goto IL_0063;
		}
		goto IL_00e0;
		IL_001a:
		bISmOqRLj.UserAgent = txt_userAgent.Text.Trim();
		ThQWAffL2WsfFYlkyt();
		if (!V66Eoqd7mDtvPQYGk6())
		{
			num = 5;
			if (1 == 0)
			{
				goto IL_0051;
			}
		}
		else
		{
			num = 4;
		}
		goto IL_00e0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object kOtnK6niuAH1Gkxx2v(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((string)P_0).Trim();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void cRujvvRSId6Y7H7g35(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Selector)P_0).SelectedValue = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool ThQWAffL2WsfFYlkyt()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool V66Eoqd7mDtvPQYGk6()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void zsO5ZY6oHRHHYKjT4w(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		Application.LoadComponent(P_0, (Uri)P_1);
	}
}
