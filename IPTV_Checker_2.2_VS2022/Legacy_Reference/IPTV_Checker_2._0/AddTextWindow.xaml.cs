using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Tet9EVe2hjLaMPCwnR;

namespace IPTV_Checker_2._0;

public partial class AddTextWindow : Window, IComponentConnector
{
	public string str;

	internal TextBox txt_input;

	internal Button btn_clear_txt;

	internal Button btn_add_text;

	private bool sEsusimvm;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AddTextWindow()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 1;
		int num;
		if (!hZJXvZlJEbnOVl4V6l())
		{
			num = 2;
			if (false)
			{
				goto IL_0026;
			}
		}
		else
		{
			num = 4;
		}
		goto IL_0059;
		IL_0026:
		InitializeComponent();
		num = 5;
		goto IL_0059;
		IL_0059:
		while (true)
		{
			switch (num)
			{
			case 3:
				break;
			case 1:
			case 4:
				str = string.Empty;
				YNyhqstoguQFdYx9gm(this);
				break;
			default:
				goto IL_0076;
			case 0:
			case 2:
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				goto case 1;
			case 5:
				return;
			}
			break;
			IL_0076:
			num = 3;
		}
		goto IL_0026;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void QgMAqy8oo(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		txt_input.Text = string.Empty;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void L4vYq234y(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		str = ((string)tdXEGeHnVDS12GFcME(txt_input)).Trim();
		Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void YNyhqstoguQFdYx9gm(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Window)P_0)._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool o86hiIjyNp10giy1Ai()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool hZJXvZlJEbnOVl4V6l()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object tdXEGeHnVDS12GFcME(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((TextBox)P_0).Text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void wtUa427eulooS0vVYS(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		Application.LoadComponent(P_0, (Uri)P_1);
	}
}
