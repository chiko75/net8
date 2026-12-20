using System;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using Newtonsoft.Json.Linq;
using Tet9EVe2hjLaMPCwnR;
using h7TGI2V2DxS0jVUq1r;

namespace IPTV_Checker_2._0;

public class Updater
{
	private string aQiCIYncg;

	public static string currentVersion;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Updater()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				Task.Run([MethodImpl(MethodImplOptions.NoInlining)] () =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					HrpgjL5hl();
				});
				num = 5;
				if (0 == 0)
				{
					break;
				}
				goto case 0;
			case 0:
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				e75BOmV8vf6yBPGJf2();
				if (FORYl1iSSjQaESAJNv())
				{
					num = 3;
					if (0 == 0)
					{
						break;
					}
					goto case 1;
				}
				num = 4;
				if (1 == 0)
				{
					return;
				}
				break;
			case 1:
			case 3:
				aQiCIYncg = odxtI4JlJJrScg7Mtm.AkUehurNQF(654);
				base._002Ector();
				goto default;
			case 5:
				return;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void HrpgjL5hl()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			object obj = oeSyEuc5BTvUL4LXTK(new WebClient().DownloadString(aQiCIYncg));
			string text = ((object)((JToken)obj).SelectToken(odxtI4JlJJrScg7Mtm.AkUehurNQF(754))).ToString();
			((object)((JToken)obj).SelectToken(odxtI4JlJJrScg7Mtm.AkUehurNQF(782))).ToString();
			((object)((JToken)obj).SelectToken((string)ySjRVyJLMMTNr2TMwr(800))).ToString();
			bool flag = Convert.ToBoolean(((JToken)obj).SelectToken((string)ySjRVyJLMMTNr2TMwr(810)));
			_ = 0;
			int num = ((!FORYl1iSSjQaESAJNv()) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 5;
						break;
					}
					return;
				case 0:
				case 3:
					if (text != currentVersion)
					{
						goto case 1;
					}
					return;
				case 1:
				case 2:
					MessageBox.Show(odxtI4JlJJrScg7Mtm.AkUehurNQF(828) + currentVersion + odxtI4JlJJrScg7Mtm.AkUehurNQF(876) + text + odxtI4JlJJrScg7Mtm.AkUehurNQF(910), (string)kIyE4D9vXhG3ysrGMQ(odxtI4JlJJrScg7Mtm.AkUehurNQF(956), currentVersion), MessageBoxButton.OK, MessageBoxImage.Exclamation);
					Process.Start(odxtI4JlJJrScg7Mtm.AkUehurNQF(986));
					goto case 4;
				default:
					num = 4;
					break;
				case 5:
					Environment.Exit(0);
					return;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Updater()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
		currentVersion = (string)ySjRVyJLMMTNr2TMwr(1078);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void H7JSgKuxK()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		HrpgjL5hl();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool FORYl1iSSjQaESAJNv()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool e75BOmV8vf6yBPGJf2()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object oeSyEuc5BTvUL4LXTK(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return JObject.Parse((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ySjRVyJLMMTNr2TMwr(int P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return odxtI4JlJJrScg7Mtm.AkUehurNQF(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object kIyE4D9vXhG3ysrGMQ(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (string)P_0 + (string)P_1;
	}
}
