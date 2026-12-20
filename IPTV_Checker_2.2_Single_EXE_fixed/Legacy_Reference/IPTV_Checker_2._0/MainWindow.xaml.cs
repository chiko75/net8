using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using FAmAshUAL5GuZbAwJV;
using IPTV_Checker_2._0.Models;
using Microsoft.Win32;
using Tet9EVe2hjLaMPCwnR;
using h7TGI2V2DxS0jVUq1r;

namespace IPTV_Checker_2._0;

public partial class MainWindow : Window, IComponentConnector
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBtn_check_Click_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public MainWindow _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			JxY0KmGbVt9iWS9typf();
			int num;
			if (VXIW7XGGEplnNfStD4O())
			{
				num = 4;
			}
			else
			{
				num = 3;
				if (JxY0KmGbVt9iWS9typf())
				{
					goto IL_0060;
				}
			}
			goto IL_020e;
			IL_0043:
			int num2 = _003C_003E1__state;
			goto IL_0060;
			IL_0028:
			_003C_003Et__builder.SetResult();
			num = 5;
			if (!VXIW7XGGEplnNfStD4O())
			{
				goto IL_0043;
			}
			goto IL_020e;
			IL_020e:
			while (true)
			{
				switch (num)
				{
				case 2:
					break;
				case 0:
				case 4:
					goto IL_0043;
				case 1:
				case 3:
					goto IL_0060;
				default:
					num = 2;
					continue;
				case 5:
					return;
				}
				break;
			}
			goto IL_0028;
			IL_0060:
			MainWindow mainWindow = _003C_003E4__this;
			try
			{
				int num3;
				if (num2 != 0)
				{
					lLNJtZGUn8cvejes4F1(mainWindow.btn_reset, false);
					num3 = 5;
					goto IL_0189;
				}
				TaskAwaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num2 = (_003C_003E1__state = -1);
				goto IL_00f1;
				IL_0159:
				num2 = (_003C_003E1__state = 0);
				_003C_003Eu__1 = awaiter;
				_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
				return;
				IL_0136:
				FfUHxTGwGRskxJVKwf7(mainWindow.zmgeyXyM6H);
				mainWindow.btn_reset.IsEnabled = true;
				num3 = 7;
				if (false)
				{
					goto IL_0159;
				}
				goto IL_0189;
				IL_0189:
				while (true)
				{
					switch (num3)
					{
					case 1:
					case 6:
						break;
					case 5:
						goto IL_0099;
					case 2:
						return;
					case 0:
					case 4:
						goto end_IL_0189;
					case 3:
						goto IL_0159;
					default:
						num3 = 2;
						continue;
					case 7:
						foSGukGkWH2vcbwsU4T(odxtI4JlJJrScg7Mtm.AkUehurNQF(4080), odxtI4JlJJrScg7Mtm.AkUehurNQF(4136), MessageBoxButton.OK, MessageBoxImage.Asterisk);
						goto end_IL_0067;
					}
					if (!awaiter.IsCompleted)
					{
						num3 = 3;
						continue;
					}
					goto IL_00f1;
					IL_0099:
					mainWindow.zmgeyXyM6H.CheckStatus = CheckStatus.Checking;
					awaiter = mainWindow.zmgeyXyM6H.efmkUuYxS().GetAwaiter();
					VXIW7XGGEplnNfStD4O();
					num3 = ((!JxY0KmGbVt9iWS9typf()) ? 6 : 0);
					continue;
					end_IL_0189:
					break;
				}
				goto IL_0136;
				IL_00f1:
				awaiter.GetResult();
				if (mainWindow.zmgeyXyM6H.CheckStatus == CheckStatus.Stopping)
				{
					mainWindow.zmgeyXyM6H.CheckStatus = CheckStatus.Stopped;
				}
				else
				{
					mainWindow.zmgeyXyM6H.CheckStatus = CheckStatus.Finished;
				}
				goto IL_0136;
				end_IL_0067:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			goto IL_0028;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void lLNJtZGUn8cvejes4F1(object P_0, bool P_1)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			((UIElement)P_0).IsEnabled = P_1;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void FfUHxTGwGRskxJVKwf7(object P_0)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			((k9I9pvpm821CFfu1oQ)P_0).O0EqB3Bkq();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static MessageBoxResult foSGukGkWH2vcbwsU4T(object P_0, object P_1, MessageBoxButton P_2, MessageBoxImage P_3)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return MessageBox.Show((string)P_0, (string)P_1, P_2, P_3);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool VXIW7XGGEplnNfStD4O()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool JxY0KmGbVt9iWS9typf()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public Status status;

		public MainWindow _003C_003E4__this;

		public Func<Channel, bool> _003C_003E9__3;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass14_0()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CFilterResults_003Eb__0(Channel w)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return w.Status == status;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal object _003CFilterResults_003Eb__1(Channel w)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return _003C_003E4__this.PuHyiqVk2k(w, _003C_003E4__this.E7EeJ6TSLL);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal object _003CFilterResults_003Eb__2(Channel w)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return _003C_003E4__this.PuHyiqVk2k(w, _003C_003E4__this.E7EeJ6TSLL);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CFilterResults_003Eb__3(Channel w)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return w.Name.ToLower().Contains(_003C_003E4__this.txt_search.Text);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool Xp4pDWGWsL9hi3URgaj()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool cNMMXCGYQDm0GnE92o0()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public string x;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass24_0()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CMenu_delete_Click_003Eb__0(Channel w)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return w.URL == x;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool dJd1nfG01GEMNbhTQhN()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool iT3TW3Gpr7OoHo6jYPO()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return false;
		}
	}

	private k9I9pvpm821CFfu1oQ zmgeyXyM6H;

	private ListSortDirection aB2eeT5bEW;

	private string E7EeJ6TSLL;

	internal Button btn_Twitter;

	internal Button btn_paypal;

	internal Button btn_add_m3u8;

	internal Button btn_add_text;

	internal Button btn_reset;

	internal Button btn_check;

	internal Button btn_stop;

	internal Button btn_save;

	internal Button btn_settings;

	internal Button btn_about;

	internal TextBlock lbl_checked;

	internal GroupBox group_search;

	internal TextBox txt_search;

	internal GroupBox group_status;

	internal RadioButton radio_online;

	internal RadioButton radio_offline;

	internal RadioButton radio_unchecked;

	internal RadioButton radio_all;

	internal DataGrid datagrid;

	internal MenuItem menu_play;

	internal MenuItem menu_copy_url;

	internal MenuItem menu_copy_list;

	internal MenuItem menu_rename;

	internal MenuItem menu_get_server_channels;

	internal MenuItem menu_delete;

	internal Button btn_up;

	internal Button btn_down;

	private bool KffeDIe0NA;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainWindow()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		HEXxZfSkysheIYlFUHR();
		int num = (yLbgIESW3FnKpbfVNSX() ? 4 : 6);
		while (true)
		{
			switch (num)
			{
			case 5:
				nJ563BSYBAat9ts4I77(this, new RoutedEventHandler(H9Tyt0PVHN));
				yDrOKDS0UJIDf1BD6tA(datagrid, new DataGridSortingEventHandler(E8AyFdJ2Ik));
				goto case 2;
			default:
				num = 2;
				continue;
			case 3:
				iAryfdcXMT();
				IXwRJkSewpKw520iBQM(btn_reset, false);
				num = 7;
				if (yLbgIESW3FnKpbfVNSX())
				{
				}
				continue;
			case 2:
				Title = (string)jZxM1PSp4TydIbmqZNg(Title, Updater.currentVersion);
				num = 3;
				continue;
			case 0:
			case 6:
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				break;
			case 1:
			case 4:
				break;
			case 7:
				return;
			}
			zmgeyXyM6H = new k9I9pvpm821CFfu1oQ();
			E7EeJ6TSLL = "";
			base._002Ector();
			InitializeComponent();
			DataContext = zmgeyXyM6H;
			num = 5;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void E8AyFdJ2Ik(object P_0, DataGridSortingEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 6;
		ListSortDirection? sortDirection = default;
		DataGridColumn column = default;
		while (true)
		{
			switch (num)
			{
			case 2:
			case 5:
				if (sortDirection.HasValue)
				{
					sortDirection = P_1.Column.SortDirection;
					if (sortDirection.Value == ListSortDirection.Ascending)
					{
						goto case 0;
					}
					aB2eeT5bEW = ListSortDirection.Ascending;
					I7kyOuebDQ();
					num = 3;
					break;
				}
				aB2eeT5bEW = ListSortDirection.Ascending;
				I7kyOuebDQ();
				num = 7;
				break;
			default:
				num = 0;
				break;
			case 0:
				aB2eeT5bEW = ListSortDirection.Descending;
				I7kyOuebDQ();
				return;
			case 3:
				return;
			case 1:
			case 4:
				E7EeJ6TSLL = ((Binding)column.ClipboardContentBinding).Path.Path;
				new Channel();
				sortDirection = P_1.Column.SortDirection;
				goto case 2;
			case 6:
				column = P_1.Column;
				_ = 1;
				if (yLbgIESW3FnKpbfVNSX())
				{
					num = 5;
					break;
				}
				num = 4;
				if (1 == 0)
				{
					return;
				}
				break;
			case 7:
				return;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void I7kyOuebDQ()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 0;
		List<Channel> list = default;
		List<Channel>.Enumerator enumerator = default;
		while (true)
		{
			switch (num)
			{
			case 1:
			case 2:
				list = zmgeyXyM6H.Channels.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Channel P_0) =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					return PuHyiqVk2k(P_0, E7EeJ6TSLL);
				}).ToList();
				goto IL_0061;
			default:
				enumerator = list.GetEnumerator();
				num = 6;
				if (HEXxZfSkysheIYlFUHR())
				{
					break;
				}
				goto case 5;
			case 5:
				if (aB2eeT5bEW != ListSortDirection.Ascending)
				{
					list = zmgeyXyM6H.Channels.OrderByDescending([MethodImpl(MethodImplOptions.NoInlining)] (Channel P_0) =>
					{
						while (false)
						{
							_ = ((object[])null)[0];
						}
						return PuHyiqVk2k(P_0, E7EeJ6TSLL);
					}).ToList();
					goto IL_0061;
				}
				_ = 1;
				if (yLbgIESW3FnKpbfVNSX())
				{
					num = 4;
					if (0 == 0)
					{
						break;
					}
					goto default;
				}
				num = 1;
				break;
			case 0:
				list = new List<Channel>();
				num = 5;
				break;
			case 6:
				{
					try
					{
						while (enumerator.MoveNext())
						{
							Channel current = enumerator.Current;
							yLbgIESW3FnKpbfVNSX();
							int num2;
							if (HEXxZfSkysheIYlFUHR())
							{
								num2 = 2;
							}
							else
							{
								num2 = 3;
								if (1 == 0)
								{
									continue;
								}
							}
							switch (num2)
							{
							case 0:
							case 2:
								zmgeyXyM6H.Channels.Add(current);
								break;
							}
						}
						return;
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				IL_0061:
				zmgeyXyM6H.Channels.Clear();
				goto default;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private object PuHyiqVk2k(Channel P_0, string P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		PropertyInfo propertyInfo = (PropertyInfo)aZTkKgSFXBcZ5T94hUH(P_0.GetType(), P_1);
		if (propertyInfo != null)
		{
			return propertyInfo.GetValue(P_0);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void iAryfdcXMT()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 0;
		int num;
		if (HEXxZfSkysheIYlFUHR())
		{
			num = 4;
			if (!HEXxZfSkysheIYlFUHR())
			{
				goto IL_002a;
			}
		}
		else
		{
			num = 3;
			if (yLbgIESW3FnKpbfVNSX())
			{
				goto IL_0072;
			}
		}
		goto IL_00a6;
		IL_00a6:
		RegistryStore registryStore = default;
		while (true)
		{
			switch (num)
			{
			case 5:
				break;
			case 0:
			case 4:
				registryStore = new RegistryStore();
				goto case 1;
			case 2:
				goto IL_0072;
			default:
				num = 5;
				continue;
			case 1:
			case 3:
				zmgeyXyM6H.nJL8KyGK2(registryStore.Vlc_Location);
				num = 2;
				continue;
			case 6:
				return;
			}
			break;
		}
		goto IL_002a;
		IL_0072:
		zmgeyXyM6H.xfMKK7v5m(registryStore.UserAgent);
		zmgeyXyM6H.NumTries = registryStore.NumTries;
		goto IL_002a;
		IL_002a:
		zmgeyXyM6H.vBCyssgOe2(registryStore.Timeout);
		idnsH2SfPfCjj41NkX6(zmgeyXyM6H, registryStore.NumThreads);
		num = 6;
		goto IL_00a6;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void H9Tyt0PVHN(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		ServicePointManager.DefaultConnectionLimit = 500;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void eXoykVYWK6(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 2;
		if (false)
		{
			goto IL_001a;
		}
		goto IL_006c;
		IL_001a:
		if (zmgeyXyM6H.K4PXmtmNN().Count > 0)
		{
			btn_reset.IsEnabled = true;
			return;
		}
		btn_reset.IsEnabled = false;
		num = 7;
		goto IL_006c;
		IL_006c:
		OpenFileDialog openFileDialog = default;
		while (true)
		{
			switch (num)
			{
			case 0:
			case 4:
				break;
			case 1:
				openFileDialog.ShowDialog();
				goto default;
			default:
				_ = 1;
				if (!yLbgIESW3FnKpbfVNSX())
				{
					num = 6;
					continue;
				}
				num = 0;
				if (0 == 0)
				{
					continue;
				}
				goto case 5;
			case 2:
				openFileDialog = new OpenFileDialog();
				num = 5;
				continue;
			case 3:
			case 6:
				if ((string)KuXB9ISRp3qLXn5Nx4S(openFileDialog) != string.Empty)
				{
					zmgeyXyM6H.YXCOJ5rVx(File.ReadAllText(openFileDialog.FileName));
				}
				txt_search.Text = string.Empty;
				radio_all.IsChecked = true;
				s7Hy9AwfM6();
				break;
			case 5:
				yPvFyJSdCabiimLUot0(openFileDialog, "");
				openFileDialog.Filter = odxtI4JlJJrScg7Mtm.AkUehurNQF(3008);
				openFileDialog.InitialDirectory = (string)NcRFFoSneB5ESl6qBxV(Environment.SpecialFolder.Desktop);
				num = 1;
				continue;
			case 7:
				return;
			}
			break;
		}
		goto IL_001a;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void rGny086toP(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 1;
		int num;
		if (!yLbgIESW3FnKpbfVNSX())
		{
			num = 3;
		}
		else
		{
			num = 1;
			if (false)
			{
				return;
			}
		}
		while (true)
		{
			switch (num)
			{
			default:
				btn_reset.IsEnabled = false;
				num = 5;
				if (true)
				{
					continue;
				}
				break;
			case 0:
			case 3:
				break;
			case 4:
				zmgeyXyM6H.tBPthrta3();
				goto default;
			case 5:
				return;
			}
			aB2eeT5bEW = ListSortDirection.Ascending;
			num = 4;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CBtn_check_Click_003Ed__11))]
	private void x5iyqIgTZi(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 5;
		_003CBtn_check_Click_003Ed__11 stateMachine = default;
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = default;
		while (true)
		{
			switch (num)
			{
			case 5:
				stateMachine._003C_003E4__this = this;
				yLbgIESW3FnKpbfVNSX();
				num = ((!HEXxZfSkysheIYlFUHR()) ? 2 : 4);
				break;
			case 1:
			case 4:
				stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
				stateMachine._003C_003E1__state = -1;
				num = 0;
				break;
			default:
				asyncVoidMethodBuilder.Start(ref stateMachine);
				num = 6;
				if (0 == 0)
				{
					break;
				}
				goto case 0;
			case 0:
				asyncVoidMethodBuilder = stateMachine._003C_003Et__builder;
				goto default;
			case 6:
				return;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Xliy7omrOh(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			zmgeyXyM6H.CheckStatus = CheckStatus.Stopping;
			zmgeyXyM6H.Stop();
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void m5uyQbAC3X(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		yLbgIESW3FnKpbfVNSX();
		int num;
		if (HEXxZfSkysheIYlFUHR())
		{
			num = 3;
		}
		else
		{
			num = 6;
			if (!HEXxZfSkysheIYlFUHR())
			{
				goto IL_00f0;
			}
		}
		goto IL_008d;
		IL_0117:
		int count = default;
		int count2 = default;
		MessageBox.Show((string)M2v4TWS697gSO8LDDdQ(odxtI4JlJJrScg7Mtm.AkUehurNQF(3094), count - count2), "", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		goto IL_013c;
		IL_00f0:
		s7Hy9AwfM6();
		count = zmgeyXyM6H.K4PXmtmNN().Count;
		num = 4;
		if (HEXxZfSkysheIYlFUHR())
		{
			goto IL_008d;
		}
		goto IL_0117;
		IL_008d:
		AddTextWindow addTextWindow = default;
		while (true)
		{
			switch (num)
			{
			case 0:
			case 3:
				addTextWindow = new AddTextWindow();
				num = 5;
				continue;
			case 2:
			case 6:
				count2 = zmgeyXyM6H.K4PXmtmNN().Count;
				zmgeyXyM6H.YXCOJ5rVx(addTextWindow.str);
				txt_search.Text = string.Empty;
				radio_all.IsChecked = true;
				break;
			default:
				num = 1;
				if (true)
				{
					continue;
				}
				goto case 5;
			case 5:
				addTextWindow.ShowDialog();
				if (addTextWindow.str != string.Empty)
				{
					goto case 2;
				}
				goto IL_013c;
			case 1:
				break;
			case 4:
				goto IL_0117;
			case 7:
				return;
			}
			break;
		}
		goto IL_00f0;
		IL_013c:
		if (zmgeyXyM6H.K4PXmtmNN().Count > 0)
		{
			btn_reset.IsEnabled = true;
			return;
		}
		IXwRJkSewpKw520iBQM(btn_reset, false);
		num = 7;
		if (false)
		{
			return;
		}
		goto IL_008d;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void s7Hy9AwfM6()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 8;
		_003C_003Ec__DisplayClass14_0 obj = default;
		bool? isChecked = default;
		bool flag = default;
		IEnumerator<Channel> enumerator = default;
		while (true)
		{
			switch (num)
			{
			case 9:
				obj._003C_003E4__this = this;
				HEXxZfSkysheIYlFUHR();
				num = (yLbgIESW3FnKpbfVNSX() ? 5 : 3);
				break;
			case 6:
				if (isChecked == flag)
				{
					obj.status = Status.All;
					num = 0;
					break;
				}
				goto case 0;
			case 5:
			case 7:
			{
				List<Channel> list = ((obj.status == Status.All) ? zmgeyXyM6H.K4PXmtmNN() : zmgeyXyM6H.K4PXmtmNN().Where(obj._003CFilterResults_003Eb__0).ToList());
				if (E7EeJ6TSLL != "")
				{
					if (aB2eeT5bEW == ListSortDirection.Ascending)
					{
						list = list.OrderBy(obj._003CFilterResults_003Eb__1).ToList();
					}
					if (aB2eeT5bEW == ListSortDirection.Descending)
					{
						list = list.OrderByDescending(obj._003CFilterResults_003Eb__2).ToList();
					}
				}
				if (txt_search.Text.Trim() == string.Empty)
				{
					JnB9wRSijd9oihiX7Fk(zmgeyXyM6H.Channels);
					foreach (Channel item in list)
					{
						_ = 1;
						int num3;
						if (!yLbgIESW3FnKpbfVNSX())
						{
							num3 = 2;
						}
						else
						{
							num3 = 3;
							if (yLbgIESW3FnKpbfVNSX())
							{
								continue;
							}
						}
						switch (num3)
						{
						case 0:
						case 2:
							zmgeyXyM6H.Channels.Add(item);
							break;
						}
					}
					goto IL_039c;
				}
				JnB9wRSijd9oihiX7Fk(zmgeyXyM6H.Channels);
				enumerator = list.Where(obj._003CFilterResults_003Eb__3).GetEnumerator();
				num = 4;
				if (yLbgIESW3FnKpbfVNSX())
				{
				}
				break;
			}
			case 10:
				isChecked = radio_unchecked.IsChecked;
				flag = true;
				if (isChecked != flag)
				{
					goto case 5;
				}
				num = 1;
				if (0 == 0)
				{
					break;
				}
				goto case 8;
			case 8:
				obj = new _003C_003Ec__DisplayClass14_0();
				num = 9;
				break;
			case 0:
				if (radio_offline.IsChecked == true)
				{
					obj.status = Status.Offline;
				}
				if (radio_online.IsChecked == true)
				{
					obj.status = Status.Online;
				}
				goto case 10;
			default:
				num = 10;
				break;
			case 4:
				try
				{
					while (lpExtwSVTmJkjACpuc6(enumerator))
					{
						Channel current = enumerator.Current;
						HEXxZfSkysheIYlFUHR();
						int num2;
						if (!yLbgIESW3FnKpbfVNSX())
						{
							num2 = 2;
							if (!HEXxZfSkysheIYlFUHR())
							{
								goto IL_0331;
							}
						}
						else
						{
							num2 = 3;
							if (false)
							{
								continue;
							}
						}
						switch (num2)
						{
						case 0:
						case 2:
							break;
						default:
							continue;
						}
						goto IL_0331;
						IL_0331:
						zmgeyXyM6H.Channels.Add(current);
					}
				}
				finally
				{
					if (enumerator != null)
					{
						dCYvaqScgoBOny7qMp0(enumerator);
					}
				}
				goto IL_039c;
			case 1:
				obj.status = Status.Unchecked;
				goto case 5;
			case 2:
			case 3:
				obj.status = Status.All;
				isChecked = radio_all.IsChecked;
				flag = true;
				num = 6;
				if (!HEXxZfSkysheIYlFUHR())
				{
					return;
				}
				break;
			case 11:
				return;
				IL_039c:
				ybljZrSJvUQpfECUVpI(zmgeyXyM6H, zmgeyXyM6H.Channels.Count);
				num = 11;
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vR7ypujC3K(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		new AboutWindow().ShowDialog();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WxiyVSe7dH(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		zmgeyXyM6H.Save();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void f7PywiyS9S(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		pG6yZItB9x();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Lncy5W1SFq(object P_0, MouseButtonEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		pG6yZItB9x();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void pG6yZItB9x()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			if (zmgeyXyM6H.rgB3IIe8r() != string.Empty)
			{
				HEXxZfSkysheIYlFUHR();
				int num = (yLbgIESW3FnKpbfVNSX() ? 3 : 2);
				Channel channel = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					case 2:
						channel = (Channel)datagrid.SelectedItem;
						break;
					case 4:
						return;
					}
					Process.Start(zmgeyXyM6H.rgB3IIe8r(), channel.URL);
					num = 4;
					if (yLbgIESW3FnKpbfVNSX())
					{
					}
				}
			}
			MessageBox.Show(odxtI4JlJJrScg7Mtm.AkUehurNQF(3170), odxtI4JlJJrScg7Mtm.AkUehurNQF(3302), MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YE1yXJTDEn(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			List<int> list = yBJybrIH3Q();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int item in list)
			{
				yLbgIESW3FnKpbfVNSX();
				switch ((!HEXxZfSkysheIYlFUHR()) ? 3 : 2)
				{
				case 0:
				case 2:
					stringBuilder.AppendLine(zmgeyXyM6H.Channels[item].URL);
					break;
				}
			}
			Clipboard.SetText(stringBuilder.ToString().Trim());
			MessageBox.Show(odxtI4JlJJrScg7Mtm.AkUehurNQF(3326), odxtI4JlJJrScg7Mtm.AkUehurNQF(3410), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Jpryv3Lb5O(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			List<int> list = yBJybrIH3Q();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int item in list)
			{
				yLbgIESW3FnKpbfVNSX();
				int num = ((!HEXxZfSkysheIYlFUHR()) ? 3 : 2);
				while (true)
				{
					switch (num)
					{
					case 0:
					case 2:
						stringBuilder.AppendLine(odxtI4JlJJrScg7Mtm.AkUehurNQF(3440) + zmgeyXyM6H.Channels[item].Name);
						goto IL_00ae;
					default:
						goto IL_00ae;
					case 4:
						break;
					}
					break;
					IL_00ae:
					stringBuilder.AppendLine(zmgeyXyM6H.Channels[item].URL);
					num = 4;
				}
			}
			Clipboard.SetText(stringBuilder.ToString().Trim());
			MessageBox.Show(odxtI4JlJJrScg7Mtm.AkUehurNQF(3326), odxtI4JlJJrScg7Mtm.AkUehurNQF(3466), MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void omryhnT5Dg(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			Channel channel = (Channel)datagrid.SelectedItem;
			int num = 4;
			RenameWindow renameWindow = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					renameWindow = new RenameWindow(channel.Name);
					_ = 0;
					num = ((!HEXxZfSkysheIYlFUHR()) ? 3 : 0);
					break;
				default:
					channel.Name = renameWindow.ChannelName.Trim();
					num = 5;
					break;
				case 0:
				case 1:
					renameWindow.ShowDialog();
					if ((string)RbC35wS9v8KSuOmQyq0(renameWindow.ChannelName) != string.Empty)
					{
						goto default;
					}
					return;
				case 5:
					RBUAeRSvJiqgIEjalfc(odxtI4JlJJrScg7Mtm.AkUehurNQF(3502), odxtI4JlJJrScg7Mtm.AkUehurNQF(3584), MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void FUcy2Pwm6E(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			string text = ((Channel)eCWsyVSDs0fQiEQ6oP2(datagrid)).URL.Trim();
			_ = 1;
			int num;
			if (!yLbgIESW3FnKpbfVNSX())
			{
				num = 2;
				if (yLbgIESW3FnKpbfVNSX())
				{
					goto IL_0045;
				}
			}
			else
			{
				num = 4;
			}
			goto IL_0104;
			IL_0104:
			while (true)
			{
				switch (num)
				{
				case 0:
				case 2:
					break;
				case 1:
				case 4:
					goto IL_009b;
				default:
					num = 3;
					continue;
				case 3:
					goto IL_012b;
				case 5:
					RBUAeRSvJiqgIEjalfc(bQ0ul9SBkbpaAtdOAuj(3756), odxtI4JlJJrScg7Mtm.AkUehurNQF(3836), MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
				break;
			}
			goto IL_0045;
			IL_012b:
			string text2 = default;
			MyRKf2Sj6UyIVMT5BIW(zmgeyXyM6H, text2);
			s7Hy9AwfM6();
			num = 5;
			goto IL_0104;
			IL_0045:
			string[] array = text.Split('/');
			string text3 = ((Capture)FenlxyS4CZH1LTwXMeF(text, odxtI4JlJJrScg7Mtm.AkUehurNQF(3616), RegexOptions.IgnoreCase)).Value.Trim();
			string text4 = array[array.Length - 3].Trim();
			string text5 = array[array.Length - 2].Trim();
			goto IL_009b;
			IL_009b:
			text = text3 + odxtI4JlJJrScg7Mtm.AkUehurNQF(3644) + text4 + odxtI4JlJJrScg7Mtm.AkUehurNQF(3682) + text5 + (string)bQ0ul9SBkbpaAtdOAuj(3706);
			WebClient webClient = new WebClient();
			tCFy5mSXExbkXhiagh5(webClient, Encoding.UTF8);
			text2 = (string)FvaLqdSrQwZZXXj5EVO(webClient, text);
			goto IL_012b;
		}
		catch (Exception ex)
		{
			MessageBox.Show((string)bQ0ul9SBkbpaAtdOAuj(3870) + ex.Message, odxtI4JlJJrScg7Mtm.AkUehurNQF(3836), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void gbvy63fTf1(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		yLbgIESW3FnKpbfVNSX();
		int num;
		if (HEXxZfSkysheIYlFUHR())
		{
			num = 2;
		}
		else
		{
			num = 3;
			if (!HEXxZfSkysheIYlFUHR())
			{
				goto IL_0124;
			}
		}
		goto IL_00e1;
		IL_00e1:
		List<string> list = default;
		List<string>.Enumerator enumerator2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
			case 3:
				foreach (object selectedItem in datagrid.SelectedItems)
				{
					_ = 0;
					switch ((!HEXxZfSkysheIYlFUHR()) ? 3 : 2)
					{
					case 0:
					case 2:
						list.Add(((Channel)selectedItem).URL);
						break;
					}
				}
				enumerator2 = list.GetEnumerator();
				break;
			default:
				goto IL_00fe;
			case 0:
			case 2:
				list = new List<string>();
				goto case 1;
			case 4:
				break;
			case 5:
				return;
			}
			break;
			IL_00fe:
			num = 4;
		}
		goto IL_0124;
		IL_0124:
		try
		{
			while (enumerator2.MoveNext())
			{
				_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass24_0();
				_ = 0;
				int num2;
				if (HEXxZfSkysheIYlFUHR())
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
					if (false)
					{
						continue;
					}
				}
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0146;
					case 0:
					case 2:
						CS_0024_003C_003E8__locals2.x = enumerator2.Current;
						goto IL_0146;
					case 4:
						break;
					}
					break;
					IL_0146:
					Channel item = zmgeyXyM6H.Channels.First([MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
					{
						while (false)
						{
							_ = ((object[])null)[0];
						}
						return w.URL == CS_0024_003C_003E8__locals2.x;
					});
					zmgeyXyM6H.K4PXmtmNN().Remove(item);
					num2 = 4;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		s7Hy9AwfM6();
		num = 5;
		if (yLbgIESW3FnKpbfVNSX())
		{
		}
		goto IL_00e1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void aQPylk1G3n(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VeUyHlSL5S(object P_0, TextChangedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		s7Hy9AwfM6();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BVLyE3e8Cb(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		s7Hy9AwfM6();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void hrxy1iSfRt(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		s7Hy9AwfM6();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void EQ7yj60Oe0(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		s7Hy9AwfM6();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UMWycdKMsP(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		s7Hy9AwfM6();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TrIyTZX42r(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		new SettingsWindow().ShowDialog();
		iAryfdcXMT();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void yMZyKF2HXw(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		HqsPmqSlC94JDUat2LA(odxtI4JlJJrScg7Mtm.AkUehurNQF(1156));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dDMynGDlBx(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		HqsPmqSlC94JDUat2LA(odxtI4JlJJrScg7Mtm.AkUehurNQF(1088));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void M3cy3jNZuP(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 0;
		int num;
		if (HEXxZfSkysheIYlFUHR())
		{
			num = 1;
		}
		else
		{
			num = 4;
			if (!HEXxZfSkysheIYlFUHR())
			{
				goto IL_0075;
			}
		}
		goto IL_0042;
		IL_0075:
		List<int> list = default;
		List<int>.Enumerator enumerator = list.GetEnumerator();
		num = 5;
		if (0 == 0)
		{
			goto IL_0042;
		}
		goto IL_0088;
		IL_0088:
		list = yBJybrIH3Q();
		num = 3;
		goto IL_0042;
		IL_0042:
		switch (num)
		{
		case 3:
			if (list[0] != 0)
			{
				break;
			}
			return;
		case 0:
		case 1:
			goto IL_0088;
		case 5:
			try
			{
				while (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					yLbgIESW3FnKpbfVNSX();
					int num2;
					if (HEXxZfSkysheIYlFUHR())
					{
						num2 = 2;
					}
					else
					{
						num2 = 3;
						if (yLbgIESW3FnKpbfVNSX())
						{
							continue;
						}
					}
					switch (num2)
					{
					case 0:
					case 2:
						zmgeyXyM6H.Channels.Move(current, current - 1);
						break;
					}
				}
				return;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		goto IL_0075;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zCmy8xlwCI(object P_0, RoutedEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 0;
		int num = (HEXxZfSkysheIYlFUHR() ? 1 : 3);
		List<int>.Enumerator enumerator = default;
		List<int> list = default;
		while (true)
		{
			switch (num)
			{
			default:
				enumerator = list.GetEnumerator();
				num = 5;
				break;
			case 4:
			{
				int num3 = list[list.Count - 1];
				list.Reverse();
				if (num3 != zmgeyXyM6H.Channels.Count - 1)
				{
					goto default;
				}
				return;
			}
			case 0:
			case 1:
				list = yBJybrIH3Q();
				num = 4;
				break;
			case 5:
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						yLbgIESW3FnKpbfVNSX();
						int num2;
						if (HEXxZfSkysheIYlFUHR())
						{
							num2 = 2;
						}
						else
						{
							num2 = 3;
							if (1 == 0)
							{
								continue;
							}
						}
						switch (num2)
						{
						case 0:
						case 2:
							zmgeyXyM6H.Channels.Move(current, current + 1);
							break;
						}
					}
					return;
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private List<int> yBJybrIH3Q()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		List<int> list = new List<int>();
		for (int i = 0; i < datagrid.Items.Count; i++)
		{
			if (datagrid.SelectedItems.Contains(datagrid.Items[i]))
			{
				list.Add(i);
			}
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private object z05yzt4cwL(Channel P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return PuHyiqVk2k(P_0, E7EeJ6TSLL);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private object FeBesdnxad(Channel P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return PuHyiqVk2k(P_0, E7EeJ6TSLL);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void nJ563BSYBAat9ts4I77(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((FrameworkElement)P_0).Loaded += (RoutedEventHandler)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void yDrOKDS0UJIDf1BD6tA(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((DataGrid)P_0).Sorting += (DataGridSortingEventHandler)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object jZxM1PSp4TydIbmqZNg(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (string)P_0 + (string)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void IXwRJkSewpKw520iBQM(object P_0, bool P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((UIElement)P_0).IsEnabled = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool HEXxZfSkysheIYlFUHR()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool yLbgIESW3FnKpbfVNSX()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object aZTkKgSFXBcZ5T94hUH(Type P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return P_0.GetRuntimeProperty((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void idnsH2SfPfCjj41NkX6(object P_0, int P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((k9I9pvpm821CFfu1oQ)P_0).NumThreads = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void yPvFyJSdCabiimLUot0(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((FileDialog)P_0).FileName = (string)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object NcRFFoSneB5ESl6qBxV(Environment.SpecialFolder P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return Environment.GetFolderPath(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object KuXB9ISRp3qLXn5Nx4S(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((FileDialog)P_0).FileName;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object M2v4TWS697gSO8LDDdQ(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return string.Format((string)P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void JnB9wRSijd9oihiX7Fk(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Collection<Channel>)P_0).Clear();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool lpExtwSVTmJkjACpuc6(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((IEnumerator)P_0).MoveNext();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void dCYvaqScgoBOny7qMp0(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((IDisposable)P_0).Dispose();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ybljZrSJvUQpfECUVpI(object P_0, int P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((k9I9pvpm821CFfu1oQ)P_0).ChannelsCount = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object RbC35wS9v8KSuOmQyq0(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((string)P_0).Trim();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MessageBoxResult RBUAeRSvJiqgIEjalfc(object P_0, object P_1, MessageBoxButton P_2, MessageBoxImage P_3)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return MessageBox.Show((string)P_0, (string)P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object eCWsyVSDs0fQiEQ6oP2(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Selector)P_0).SelectedItem;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object FenlxyS4CZH1LTwXMeF(object P_0, object P_1, RegexOptions P_2)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return Regex.Match((string)P_0, (string)P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object bQ0ul9SBkbpaAtdOAuj(int P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return odxtI4JlJJrScg7Mtm.AkUehurNQF(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void tCFy5mSXExbkXhiagh5(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((WebClient)P_0).Encoding = (Encoding)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object FvaLqdSrQwZZXXj5EVO(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((WebClient)P_0).DownloadString((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void MyRKf2Sj6UyIVMT5BIW(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((k9I9pvpm821CFfu1oQ)P_0).YXCOJ5rVx((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object HqsPmqSlC94JDUat2LA(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return Process.Start((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void gqJOATStxSsmAfbpXjm(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((ButtonBase)P_0).Click += (RoutedEventHandler)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void SUAC5aSHsmOURlTAYZ0(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Control)P_0).MouseDoubleClick += (MouseButtonEventHandler)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Nq2PdsS7u5Mvr5OYB8s(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((MenuItem)P_0).Click += (RoutedEventHandler)P_1;
	}
}
