using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Tet9EVe2hjLaMPCwnR;

namespace IPTV_Checker_2._0;

public partial class RenameWindow : Window, IComponentConnector
{
	[CompilerGenerated]
	private string hfJU3d0hF;

	internal TextBox txt_channel_name;

	internal Button btn_ok;

	private bool T5BaYaaPf;

	public string ChannelName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return hfJU3d0hF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			hfJU3d0hF = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RenameWindow()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 4;
		while (true)
		{
			switch (num)
			{
			case 4:
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				ih8hoIFbDsVNBlsXtW();
				if (bHMdUteCDPEtoNCT9V())
				{
					num = 0;
					if (!ih8hoIFbDsVNBlsXtW())
					{
						break;
					}
					goto default;
				}
				num = 3;
				break;
			default:
				InitializeComponent();
				num = 5;
				if (0 == 0)
				{
					break;
				}
				goto case 0;
			case 0:
			case 1:
				base._002Ector();
				goto default;
			case 5:
				return;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RenameWindow(string channelName)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 0;
		int num = ((!bHMdUteCDPEtoNCT9V()) ? 3 : 5);
		while (true)
		{
			switch (num)
			{
			case 4:
				ChannelName = channelName;
				txt_channel_name.Text = channelName;
				num = 6;
				continue;
			case 0:
			case 5:
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				break;
			case 2:
				InitializeComponent();
				goto case 4;
			default:
				num = 4;
				continue;
			case 1:
			case 3:
				break;
			case 6:
				return;
			}
			base._002Ector();
			num = 2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uEvBnq5du(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		ChannelName = txt_channel_name.Text.Trim();
		Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool bHMdUteCDPEtoNCT9V()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool ih8hoIFbDsVNBlsXtW()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}
}
