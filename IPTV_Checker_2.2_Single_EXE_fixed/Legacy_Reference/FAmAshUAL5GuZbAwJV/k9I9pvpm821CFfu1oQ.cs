using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using IPTV_Checker_2._0;
using IPTV_Checker_2._0.DTO;
using IPTV_Checker_2._0.Models;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Tet9EVe2hjLaMPCwnR;
using h7TGI2V2DxS0jVUq1r;

namespace FAmAshUAL5GuZbAwJV;

internal class k9I9pvpm821CFfu1oQ : INotifyPropertyChanged
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public string Url;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass67_0()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CAdd_Channel_003Eb__0(Channel w)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return w.URL == Url;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool HqbeRdS3v6E0bmpJeWB()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool EOqoDFSNsHQZJUxDUN1()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_0
	{
		public List<Channel> sourceTobeChecked;

		public ParallelOptions parallelOptions;

		public k9I9pvpm821CFfu1oQ _003C_003E4__this;

		public Action<Channel> _003C_003E9__2;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass72_0()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CStarChecking_003Eb__1()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			try
			{
				Parallel.ForEach(sourceTobeChecked, parallelOptions, [MethodImpl(MethodImplOptions.NoInlining)] (Channel channel) =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					try
					{
						channel.Status = _003C_003E4__this.s7F0hGsm0(channel.URL);
						int num = 0;
						if (false)
						{
							goto IL_0031;
						}
						goto IL_013f;
						IL_0031:
						CancellationToken token = _003C_003E4__this.mokyUVDdZu.Token;
						num = 5;
						goto IL_013f;
						IL_013f:
						while (true)
						{
							IL_013f_2:
							switch (num)
							{
							case 1:
							case 4:
								_003C_003E4__this.Offline_count = Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
								{
									while (false)
									{
										_ = ((object[])null)[0];
									}
									return w.Status == Status.Offline;
								});
								_003C_003E4__this.Checked = (string)XAJ6BTSP5BbL9EcLjDo(Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
								{
									while (false)
									{
										_ = ((object[])null)[0];
									}
									return w.Status == Status.Online || w.Status == Status.Offline;
								}).ToString(), odxtI4JlJJrScg7Mtm.AkUehurNQF(2374), sourceTobeChecked.Count.ToString());
								_003C_003E4__this.CheckedPercentage = Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
								{
									while (false)
									{
										_ = ((object[])null)[0];
									}
									return w.Status == Status.Online || w.Status == Status.Offline;
								}) * 100 / sourceTobeChecked.Count;
								break;
							case 0:
								while (true)
								{
									_003C_003E4__this.Online_count = Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
									{
										while (false)
										{
											_ = ((object[])null)[0];
										}
										return w.Status == Status.Online;
									});
									_ = 1;
									if (!LhBWjdSZNcUejmw9vmQ())
									{
										break;
									}
									num = 3;
									if (0 == 0)
									{
										goto IL_013f_2;
									}
								}
								num = 4;
								if (true)
								{
									continue;
								}
								goto case 5;
							case 5:
								token.ThrowIfCancellationRequested();
								return;
							}
							break;
						}
						goto IL_0031;
					}
					catch
					{
					}
				});
			}
			catch
			{
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CStarChecking_003Eb__2(Channel channel)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			try
			{
				channel.Status = _003C_003E4__this.s7F0hGsm0(channel.URL);
				int num = 0;
				if (false)
				{
					goto IL_0031;
				}
				goto IL_013f;
				IL_0031:
				CancellationToken token = _003C_003E4__this.mokyUVDdZu.Token;
				num = 5;
				goto IL_013f;
				IL_013f:
				while (true)
				{
					IL_013f_2:
					switch (num)
					{
					case 1:
					case 4:
						_003C_003E4__this.Offline_count = Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
						{
							while (false)
							{
								_ = ((object[])null)[0];
							}
							return w.Status == Status.Offline;
						});
						_003C_003E4__this.Checked = (string)XAJ6BTSP5BbL9EcLjDo(Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
						{
							while (false)
							{
								_ = ((object[])null)[0];
							}
							return w.Status == Status.Online || w.Status == Status.Offline;
						}).ToString(), odxtI4JlJJrScg7Mtm.AkUehurNQF(2374), sourceTobeChecked.Count.ToString());
						_003C_003E4__this.CheckedPercentage = Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
						{
							while (false)
							{
								_ = ((object[])null)[0];
							}
							return w.Status == Status.Online || w.Status == Status.Offline;
						}) * 100 / sourceTobeChecked.Count;
						break;
					case 0:
						while (true)
						{
							_003C_003E4__this.Online_count = Enumerable.Count(sourceTobeChecked, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
							{
								while (false)
								{
									_ = ((object[])null)[0];
								}
								return w.Status == Status.Online;
							});
							_ = 1;
							if (!LhBWjdSZNcUejmw9vmQ())
							{
								break;
							}
							num = 3;
							if (0 == 0)
							{
								goto IL_013f_2;
							}
						}
						num = 4;
						if (true)
						{
							continue;
						}
						goto case 5;
					case 5:
						token.ThrowIfCancellationRequested();
						return;
					}
					break;
				}
				goto IL_0031;
			}
			catch
			{
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool JDZp2ySClq3aWgYsCVC()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool LhBWjdSZNcUejmw9vmQ()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return false;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object XAJ6BTSP5BbL9EcLjDo(object P_0, object P_1, object P_2)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return (string)P_0 + (string)P_1 + (string)P_2;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStarChecking_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public k9I9pvpm821CFfu1oQ _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			int num = 0;
			int num2 = default;
			_003C_003Ec__DisplayClass72_0 obj = default;
			do
			{
				IL_01e7:
				switch (num)
				{
				case 1:
				case 4:
				{
					k9I9pvpm821CFfu1oQ k9I9pvpm821CFfu1oQ2 = _003C_003E4__this;
					try
					{
						if (num2 != 0)
						{
							obj = new _003C_003Ec__DisplayClass72_0();
							obj._003C_003E4__this = _003C_003E4__this;
							k9I9pvpm821CFfu1oQ2.mokyUVDdZu = new CancellationTokenSource();
							obj.parallelOptions = new ParallelOptions();
							atfjrXSzpviBgjvc40g(obj.parallelOptions, k9I9pvpm821CFfu1oQ2.NumThreads);
							obj.parallelOptions.CancellationToken = q3SsycGTocxWOaCEV1a(k9I9pvpm821CFfu1oQ2.mokyUVDdZu);
							obj.sourceTobeChecked = k9I9pvpm821CFfu1oQ2.Channels.Where([MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
							{
								while (false)
								{
									_ = ((object[])null)[0];
								}
								return w.Status == Status.Unchecked;
							}).ToList();
							k9I9pvpm821CFfu1oQ2.RNFyabhQJ9 = false;
						}
						try
						{
							TaskAwaiter awaiter;
							int num3;
							if (num2 != 0)
							{
								awaiter = ((Task)YcnuUiGSqSFhMaSpJg7(new Action(obj._003CStarChecking_003Eb__1), k9I9pvpm821CFfu1oQ2.mokyUVDdZu.Token)).GetAwaiter();
								r14WQeSAb9b36oMAZBv();
								if (!UyL4b0SKXh14f2Thnmg())
								{
									num3 = 3;
								}
								else
								{
									num3 = 2;
									if (!r14WQeSAb9b36oMAZBv())
									{
										goto IL_0151;
									}
								}
							}
							else
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num2 = (_003C_003E1__state = -1);
								num3 = 5;
							}
							while (true)
							{
								switch (num3)
								{
								case 4:
									break;
								case 0:
								case 3:
									if (!awaiter.IsCompleted)
									{
										goto IL_0151;
									}
									goto case 5;
								case 1:
								case 2:
									goto IL_0151;
								default:
									num3 = 4;
									continue;
								case 5:
									awaiter.GetResult();
									goto end_IL_00b4;
								}
								break;
							}
							goto IL_00f6;
							IL_0151:
							num2 = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							goto IL_00f6;
							IL_00f6:
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
							end_IL_00b4:;
						}
						catch
						{
						}
					}
					catch (Exception exception)
					{
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception);
						return;
					}
					_003C_003E1__state = -2;
					break;
				}
				case 0:
					do
					{
						num2 = _003C_003E1__state;
						r14WQeSAb9b36oMAZBv();
						if (UyL4b0SKXh14f2Thnmg())
						{
							num = 3;
							continue;
						}
						num = 4;
						break;
					}
					while (false);
					goto IL_01e7;
				case 5:
					return;
				}
				_003C_003Et__builder.SetResult();
				num = 5;
			}
			while (r14WQeSAb9b36oMAZBv());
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
		internal static void atfjrXSzpviBgjvc40g(object P_0, int P_1)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			((ParallelOptions)P_0).MaxDegreeOfParallelism = P_1;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static CancellationToken q3SsycGTocxWOaCEV1a(object P_0)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return ((CancellationTokenSource)P_0).Token;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object YcnuUiGSqSFhMaSpJg7(object P_0, CancellationToken P_1)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return Task.Run((Action)P_0, P_1);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool r14WQeSAb9b36oMAZBv()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool UyL4b0SKXh14f2Thnmg()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return false;
		}
	}

	private CancellationTokenSource mokyUVDdZu;

	private bool RNFyabhQJ9;

	private int B3RyGjHdwy;

	private int IURyImyY4Y;

	private int FNoydHZPrb;

	private string hNiym7EdFC;

	private int mBNyWoa6uf;

	private int G8gyglirVj;

	private CheckStatus N4FySjQt4F;

	private string VbxyCVgJrW;

	[CompilerGenerated]
	private ObservableCollection<Channel> KtyyLMwvGC;

	[CompilerGenerated]
	private List<Channel> JlRyMHSM7u;

	[CompilerGenerated]
	private string f3myNV4Oqp;

	[CompilerGenerated]
	private string bKVyA4JvVa;

	[CompilerGenerated]
	private int oiiyYu5Ej2;

	[CompilerGenerated]
	private int ep0yuPnPGC;

	[CompilerGenerated]
	private int cS8yx0Fd3K;

	[CompilerGenerated]
	private string BGOyo7B4Wg;

	private int EEgyPlEyY0;

	[CompilerGenerated]
	private PropertyChangedEventHandler m_PropertyChanged;

	public int CheckedPercentage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return G8gyglirVj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			G8gyglirVj = g8gyglirVj;
			ytCoevjO3(odxtI4JlJJrScg7Mtm.AkUehurNQF(1518));
		}
	}

	public CheckStatus CheckStatus
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return N4FySjQt4F;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			N4FySjQt4F = n4FySjQt4F;
			ytCoevjO3(odxtI4JlJJrScg7Mtm.AkUehurNQF(1556));
		}
	}

	public ObservableCollection<Channel> Channels
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return KtyyLMwvGC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			KtyyLMwvGC = ktyyLMwvGC;
		}
	}

	public int ChannelsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return mBNyWoa6uf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			mBNyWoa6uf = num;
			ytCoevjO3(odxtI4JlJJrScg7Mtm.AkUehurNQF(1582));
		}
	}

	public int Online_count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return IURyImyY4Y;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			IURyImyY4Y = iURyImyY4Y;
			ytCoevjO3((string)R0XZpWI3ekO850wSST(1612));
		}
	}

	public int Offline_count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return FNoydHZPrb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			FNoydHZPrb = fNoydHZPrb;
			ytCoevjO3(odxtI4JlJJrScg7Mtm.AkUehurNQF(1640));
		}
	}

	public string Checked
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return hNiym7EdFC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			hNiym7EdFC = text;
			ytCoevjO3((string)R0XZpWI3ekO850wSST(1670));
		}
	}

	public int NumThreads
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return ep0yuPnPGC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			ep0yuPnPGC = num;
		}
	}

	public int NumTries
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return cS8yx0Fd3K;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			cS8yx0Fd3K = num;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			aIuTCHxHmoCcGlYGMv();
			int num;
			if (!mCuNUW1TU6F3YD04XB())
			{
				num = 1;
			}
			else
			{
				num = 3;
				if (false)
				{
					goto IL_0094;
				}
			}
			goto IL_0048;
			IL_0073:
			PropertyChangedEventHandler propertyChangedEventHandler2 = default;
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler2;
			PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler, b);
			goto IL_0028;
			IL_0028:
			propertyChangedEventHandler2 = Interlocked.CompareExchange(ref this.m_PropertyChanged, value2, propertyChangedEventHandler);
			goto IL_0094;
			IL_0048:
			while (true)
			{
				switch (num)
				{
				case 2:
				case 3:
					break;
				default:
					num = 5;
					continue;
				case 4:
					goto IL_0073;
				case 5:
					goto IL_0094;
				case 0:
				case 1:
					propertyChangedEventHandler2 = this.m_PropertyChanged;
					num = 4;
					continue;
				case 6:
					return;
				}
				break;
			}
			goto IL_0028;
			IL_0094:
			if ((object)propertyChangedEventHandler2 == propertyChangedEventHandler)
			{
				num = 6;
				goto IL_0048;
			}
			goto IL_0073;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			int num = 1;
			PropertyChangedEventHandler propertyChangedEventHandler2 = default;
			PropertyChangedEventHandler propertyChangedEventHandler = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((object)propertyChangedEventHandler2 == propertyChangedEventHandler)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					propertyChangedEventHandler2 = this.m_PropertyChanged;
					num = 5;
					continue;
				case 5:
					break;
				case 2:
				case 4:
				{
					PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler, value3);
					propertyChangedEventHandler2 = Interlocked.CompareExchange(ref this.m_PropertyChanged, value2, propertyChangedEventHandler);
					goto default;
				}
				case 6:
					return;
				}
				propertyChangedEventHandler = propertyChangedEventHandler2;
				_ = 0;
				num = (aIuTCHxHmoCcGlYGMv() ? 4 : 0);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public List<Channel> K4PXmtmNN()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return JlRyMHSM7u;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void t4Wvy1v8Z(List<Channel> P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		JlRyMHSM7u = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string SRdTt3Wsx()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return f3myNV4Oqp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void xfMKK7v5m(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		f3myNV4Oqp = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string rgB3IIe8r()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return bKVyA4JvVa;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void nJL8KyGK2(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		bKVyA4JvVa = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int NmVzILdRH()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return oiiyYu5Ej2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void vBCyssgOe2(int P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		oiiyYu5Ej2 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string clpy4JeJMN()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return BGOyo7B4Wg;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void FC5yreN8Xg(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		BGOyo7B4Wg = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ytCoevjO3(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		this.m_PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(P_0));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public k9I9pvpm821CFfu1oQ()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 6;
		if (1 == 0)
		{
			goto IL_001a;
		}
		goto IL_0099;
		IL_001a:
		xfMKK7v5m((string)R0XZpWI3ekO850wSST(0));
		Channels = new ObservableCollection<Channel>();
		Checked = odxtI4JlJJrScg7Mtm.AkUehurNQF(1794);
		Task.Run([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			i7rPnXAwS();
		});
		new Updater();
		num = 7;
		if (mCuNUW1TU6F3YD04XB())
		{
		}
		goto IL_0099;
		IL_0099:
		while (true)
		{
			switch (num)
			{
			case 5:
				break;
			case 0:
			case 2:
				VbxyCVgJrW = odxtI4JlJJrScg7Mtm.AkUehurNQF(1688);
				THaii6M2Wl73q2Xria(this);
				goto case 4;
			default:
				num = 4;
				if (true)
				{
					continue;
				}
				goto case 6;
			case 6:
				n9bV5hgOmbaJqN0M0x();
				mCuNUW1TU6F3YD04XB();
				if (aIuTCHxHmoCcGlYGMv())
				{
					num = 3;
					continue;
				}
				num = 0;
				if (!mCuNUW1TU6F3YD04XB())
				{
					continue;
				}
				goto case 4;
			case 1:
			case 3:
				B3RyGjHdwy = 5;
				goto case 0;
			case 4:
				t4Wvy1v8Z(new List<Channel>());
				num = 5;
				continue;
			case 7:
				return;
			}
			break;
		}
		goto IL_001a;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void i7rPnXAwS()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			JObject val = JObject.Parse((string)FxdfnZui889PqmyA03(new WebClient(), odxtI4JlJJrScg7Mtm.AkUehurNQF(1800)));
			FC5yreN8Xg(((object)((JToken)val).SelectToken(odxtI4JlJJrScg7Mtm.AkUehurNQF(1848))).ToString().Trim());
		}
		catch
		{
			FC5yreN8Xg(odxtI4JlJJrScg7Mtm.AkUehurNQF(1866));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void aTdF7mCp5(string P_0, string P_1 = null, string P_2 = "", string P_3 = "", string P_4 = "", string P_5 = "", string P_6 = "", string P_7 = "")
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
		goto IL_00f5;
		IL_0137:
		Channel item = default;
		K4PXmtmNN().Add(item);
		num = 6;
		if (mCuNUW1TU6F3YD04XB())
		{
			return;
		}
		goto IL_00f5;
		IL_00f5:
		_003C_003Ec__DisplayClass67_0 obj = default;
		while (true)
		{
			switch (num)
			{
			case 3:
				break;
			case 2:
			case 4:
				goto IL_0040;
			default:
				num = 5;
				continue;
			case 0:
			case 1:
				obj.Url = P_0;
				goto IL_0040;
			case 5:
				goto IL_0137;
			case 6:
				return;
			}
			break;
		}
		goto IL_001a;
		IL_0040:
		if (Enumerable.Count(Channels, obj._003CAdd_Channel_003Eb__0) == 0)
		{
			if (P_1 == null)
			{
				P_1 = string.Format((string)R0XZpWI3ekO850wSST(1884), ++EEgyPlEyY0);
			}
			item = new Channel
			{
				Name = P_1,
				URL = obj.Url,
				Server = iTCfpVfTg(obj.Url),
				GroupTag = P_2,
				AspectRatio = P_6,
				TvgLogo = P_3,
				TvgName = P_4,
				TvgShift = P_5,
				Url_EPG = P_7
			};
			goto IL_0137;
		}
		return;
		IL_001a:
		obj = new _003C_003Ec__DisplayClass67_0();
		mCuNUW1TU6F3YD04XB();
		if (aIuTCHxHmoCcGlYGMv())
		{
			num = 0;
			if (mCuNUW1TU6F3YD04XB())
			{
				goto IL_0040;
			}
		}
		else
		{
			num = 4;
		}
		goto IL_00f5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void YXCOJ5rVx(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		aIuTCHxHmoCcGlYGMv();
		int num = (mCuNUW1TU6F3YD04XB() ? 4 : 2);
		IEnumerator enumerator = default;
		string text3 = default;
		string text4 = default;
		string text2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
			case 4:
				enumerator = ((MatchCollection)CEo7UeLedFxwZ0OfjE(new Regex(odxtI4JlJJrScg7Mtm.AkUehurNQF(1928), RegexOptions.Singleline), P_0)).GetEnumerator();
				goto case 3;
			default:
				num = 3;
				if (0 == 0)
				{
					break;
				}
				goto case 3;
			case 3:
				try
				{
					while (enumerator.MoveNext())
					{
						string text = ((Match)LiWRXiQI8u9h73dspF(enumerator)).Value.Trim();
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 4:
								aTdF7mCp5(text3, (string)((text4.Length > 0) ? j9cIX6O3ShPbyxORjC(text4) : text4), text2);
								num2 = 7;
								if (true)
								{
									continue;
								}
								goto case 0;
							case 0:
								text4 = null;
								text3 = null;
								aIuTCHxHmoCcGlYGMv();
								if (!mCuNUW1TU6F3YD04XB())
								{
									num2 = 3;
									if (aIuTCHxHmoCcGlYGMv())
									{
										continue;
									}
									goto case 2;
								}
								num2 = 5;
								continue;
							case 2:
							case 5:
								EG4iQ5sur((string)R0XZpWI3ekO850wSST(2038), text);
								EG4iQ5sur(odxtI4JlJJrScg7Mtm.AkUehurNQF(2066), text);
								goto case 6;
							default:
								num2 = 6;
								continue;
							case 6:
								text4 = ((string)f3IL7Ys72RF0UeYsmX(Regex.Match(text, odxtI4JlJJrScg7Mtm.AkUehurNQF(2084)))).Trim();
								text3 = text.Replace(text4, "").Trim();
								text4 = text4.Substring(text4.LastIndexOf(odxtI4JlJJrScg7Mtm.AkUehurNQF(2094)) + 1);
								if ((string)j9cIX6O3ShPbyxORjC(text3) != string.Empty)
								{
									num2 = 4;
									if (mCuNUW1TU6F3YD04XB())
									{
									}
									continue;
								}
								break;
							case 1:
							case 3:
								text2 = "";
								text2 = EG4iQ5sur((string)R0XZpWI3ekO850wSST(1948), text);
								EG4iQ5sur(odxtI4JlJJrScg7Mtm.AkUehurNQF(1974), text);
								EG4iQ5sur(odxtI4JlJJrScg7Mtm.AkUehurNQF(1994), text);
								EG4iQ5sur(odxtI4JlJJrScg7Mtm.AkUehurNQF(2016), text);
								goto case 2;
							case 7:
								break;
							}
							break;
						}
					}
					return;
				}
				finally
				{
					if (enumerator is IDisposable disposable2)
					{
						jiPOcpmcnMYNWopEh8(disposable2);
					}
				}
			case 0:
			case 2:
				if (!((string)mWtYUJamOswSICGGaN(P_0)).Contains((string)R0XZpWI3ekO850wSST(1910)))
				{
					enumerator = new Regex(odxtI4JlJJrScg7Mtm.AkUehurNQF(2100)).Matches(P_0).GetEnumerator();
					num = 5;
					break;
				}
				goto case 1;
			case 5:
				try
				{
					while (enumerator.MoveNext())
					{
						Match match = (Match)enumerator.Current;
						aIuTCHxHmoCcGlYGMv();
						switch (mCuNUW1TU6F3YD04XB() ? 3 : 2)
						{
						case 0:
						case 2:
							aTdF7mCp5(match.Value.Trim(), string.Format(odxtI4JlJJrScg7Mtm.AkUehurNQF(2286), ++EEgyPlEyY0));
							break;
						}
					}
					return;
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string EG4iQ5sur(string P_0, string P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 5;
		if (!aIuTCHxHmoCcGlYGMv())
		{
			goto IL_001e;
		}
		goto IL_00ca;
		IL_001e:
		string text = "";
		Regex regex = default;
		if (regex.IsMatch(P_1))
		{
			aIuTCHxHmoCcGlYGMv();
			if (!mCuNUW1TU6F3YD04XB())
			{
				num = 1;
			}
			else
			{
				num = 0;
				if (false)
				{
					goto IL_00fd;
				}
			}
			goto IL_00ca;
		}
		goto IL_00fd;
		IL_00fd:
		return text;
		IL_00ca:
		while (true)
		{
			switch (num)
			{
			case 4:
				break;
			default:
				text = ((string)yd1OjI3IsxdOUYpdUQ(f3IL7Ys72RF0UeYsmX(Regex.Match(text, odxtI4JlJJrScg7Mtm.AkUehurNQF(2332))), odxtI4JlJJrScg7Mtm.AkUehurNQF(2346), "")).Trim();
				num = 6;
				if (true)
				{
					continue;
				}
				goto case 5;
			case 5:
				regex = new Regex(P_0 + odxtI4JlJJrScg7Mtm.AkUehurNQF(2312), RegexOptions.IgnoreCase);
				num = 4;
				continue;
			case 1:
			case 2:
				text = (string)j9cIX6O3ShPbyxORjC(regex.Match(P_1).Value);
				goto default;
			case 6:
				goto IL_00fd;
			}
			break;
		}
		goto IL_001e;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string iTCfpVfTg(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 4;
		if (!aIuTCHxHmoCcGlYGMv())
		{
			goto IL_001e;
		}
		goto IL_0036;
		IL_001e:
		if (P_0 != null)
		{
			goto IL_0063;
		}
		return string.Empty;
		IL_0036:
		Regex regex = default;
		while (true)
		{
			switch (num)
			{
			case 0:
			case 1:
				break;
			default:
				goto IL_0063;
			case 4:
				goto IL_0079;
			case 5:
				return (string)j9cIX6O3ShPbyxORjC(regex.Match(P_0).Value.Replace(odxtI4JlJJrScg7Mtm.AkUehurNQF(2374), ""));
			}
			break;
			IL_0079:
			regex = new Regex(odxtI4JlJJrScg7Mtm.AkUehurNQF(2352));
			_ = 0;
			num = ((!aIuTCHxHmoCcGlYGMv()) ? 3 : 0);
		}
		goto IL_001e;
		IL_0063:
		if (regex.IsMatch(P_0))
		{
			num = 5;
			goto IL_0036;
		}
		return string.Empty;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void tBPthrta3()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 0;
		int num;
		if (aIuTCHxHmoCcGlYGMv())
		{
			num = 2;
			if (false)
			{
				goto IL_0026;
			}
		}
		else
		{
			num = 3;
		}
		goto IL_0068;
		IL_00b4:
		K4PXmtmNN().Clear();
		EEgyPlEyY0 = 0;
		num = 5;
		goto IL_0068;
		IL_0068:
		while (true)
		{
			switch (num)
			{
			case 0:
			case 2:
				break;
			case 5:
				Online_count = 0;
				ChannelsCount = 0;
				Offline_count = 0;
				goto case 4;
			default:
				num = 4;
				continue;
			case 4:
				Checked = (string)R0XZpWI3ekO850wSST(1794);
				CheckedPercentage = 0;
				num = 6;
				continue;
			case 1:
			case 3:
				goto IL_00b4;
			case 6:
				return;
			}
			break;
		}
		goto IL_0026;
		IL_0026:
		Channels.Clear();
		goto IL_00b4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CStarChecking_003Ed__72))]
	public Task efmkUuYxS()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 4;
		if (false)
		{
			goto IL_001a;
		}
		goto IL_0051;
		IL_001a:
		_003CStarChecking_003Ed__72 stateMachine = default;
		stateMachine._003C_003E4__this = this;
		_ = 1;
		num = ((!mCuNUW1TU6F3YD04XB()) ? 5 : 0);
		goto IL_0051;
		IL_0051:
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		while (true)
		{
			switch (num)
			{
			case 4:
				break;
			case 0:
			case 2:
				asyncTaskMethodBuilder = stateMachine._003C_003Et__builder;
				goto case 3;
			default:
				num = 3;
				continue;
			case 1:
			case 5:
				stateMachine._003C_003Et__builder = qhen5iNSeiv2M8Pa4y();
				stateMachine._003C_003E1__state = -1;
				goto case 0;
			case 3:
				asyncTaskMethodBuilder.Start(ref stateMachine);
				num = 6;
				if (true)
				{
					continue;
				}
				goto case 6;
			case 6:
				return stateMachine._003C_003Et__builder.Task;
			}
			break;
		}
		goto IL_001a;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Status s7F0hGsm0(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		aIuTCHxHmoCcGlYGMv();
		int num;
		if (!mCuNUW1TU6F3YD04XB())
		{
			num = 5;
		}
		else
		{
			num = 2;
			if (1 == 0)
			{
				goto IL_038e;
			}
		}
		int i = default;
		Status result = default;
		while (true)
		{
			switch (num)
			{
			case 3:
				Offline_count = Enumerable.Count(Channels, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					return w.Status == Status.Offline;
				});
				goto case 4;
			default:
				num = 4;
				continue;
			case 1:
			case 2:
				for (; i <= NumTries; i++)
				{
					if (RNFyabhQJ9)
					{
						continue;
					}
					try
					{
						HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(P_0);
						httpWebRequest.Timeout = 1000 * B3RyGjHdwy;
						httpWebRequest.Method = odxtI4JlJJrScg7Mtm.AkUehurNQF(2380);
						httpWebRequest.Proxy = WebRequest.DefaultWebProxy;
						httpWebRequest.ContentType = odxtI4JlJJrScg7Mtm.AkUehurNQF(2390);
						httpWebRequest.KeepAlive = true;
						httpWebRequest.Timeout = B3RyGjHdwy * 1000;
						m7ZGqwCU5rDs2EhKWb(httpWebRequest, SRdTt3Wsx());
						hivHLQZ3WB6AabVjBf(httpWebRequest, true);
						using WebResponse webResponse = httpWebRequest.GetResponse();
						char[] array = new char[2049];
						using StreamReader streamReader = new StreamReader((Stream)c47BluP5RyAdWehunr(webResponse));
						uKcUWS5df8Ol6mLfkw(streamReader, array, 0, array.Length - 1);
						int num2 = 0;
						if (0 == 0)
						{
							while (true)
							{
								switch (num2)
								{
								case 1:
								case 2:
									break;
								case 0:
								{
									string text = new string(array);
									if (text.Length >= 10)
									{
										text = text.ToLower().Trim();
										if (text.Contains(odxtI4JlJJrScg7Mtm.AkUehurNQF(2460)) || qwELFm8n6rDunbbC42(text, odxtI4JlJJrScg7Mtm.AkUehurNQF(2472)) || qwELFm8n6rDunbbC42(text, R0XZpWI3ekO850wSST(2486)) || text.Contains(odxtI4JlJJrScg7Mtm.AkUehurNQF(2510)) || text.Contains(odxtI4JlJJrScg7Mtm.AkUehurNQF(2522)) || text.Contains(odxtI4JlJJrScg7Mtm.AkUehurNQF(2538)) || text.Contains((string)R0XZpWI3ekO850wSST(2556)))
										{
											goto case 3;
										}
										result = Status.Online;
										break;
									}
									num2 = 4;
									continue;
								}
								case 4:
									result = Status.Offline;
									goto default;
								default:
									mCuNUW1TU6F3YD04XB();
									if (!aIuTCHxHmoCcGlYGMv())
									{
										num2 = 5;
										if (mCuNUW1TU6F3YD04XB())
										{
										}
									}
									else
									{
										num2 = 1;
									}
									continue;
								case 3:
								case 5:
									result = Status.Offline;
									num2 = 6;
									continue;
								case 6:
									break;
								}
								break;
							}
						}
					}
					catch (Exception)
					{
						continue;
					}
					return result;
				}
				Online_count = Enumerable.Count(Channels, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					return w.Status == Status.Online;
				});
				num = 3;
				continue;
			case 4:
				Checked = (string)ksxoEpqqu8SnP5efs9(Enumerable.Count(Channels, [MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					return w.Status == Status.Online || w.Status == Status.Offline;
				}).ToString(), odxtI4JlJJrScg7Mtm.AkUehurNQF(2374), Channels.Count.ToString());
				num = 6;
				continue;
			case 0:
			case 5:
				i = 1;
				goto case 1;
			case 6:
				break;
			}
			break;
		}
		goto IL_038e;
		IL_038e:
		return Status.Offline;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Stop()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		RNFyabhQJ9 = true;
		mokyUVDdZu.Cancel();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Save()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		_ = 1;
		int num = (mCuNUW1TU6F3YD04XB() ? 6 : 4);
		SaveFileDialog saveFileDialog = default;
		string fileName = default;
		StringBuilder stringBuilder = default;
		IEnumerator<Channel> enumerator = default;
		string text2 = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				saveFileDialog.Filter = odxtI4JlJJrScg7Mtm.AkUehurNQF(2570);
				num = 2;
				break;
			case 2:
				saveFileDialog.FileName = "";
				saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
				saveFileDialog.ShowDialog();
				if ((string)qVUXKcAZSxtp44ft1j(saveFileDialog) != string.Empty)
				{
					fileName = saveFileDialog.FileName;
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine((string)R0XZpWI3ekO850wSST(2630));
					enumerator = Channels.GetEnumerator();
					goto default;
				}
				MessageBox.Show(odxtI4JlJJrScg7Mtm.AkUehurNQF(2922), (string)R0XZpWI3ekO850wSST(2900), MessageBoxButton.OK, MessageBoxImage.Exclamation);
				num = 7;
				break;
			case 5:
				return;
			default:
				try
				{
					while (enumerator.MoveNext())
					{
						Channel current = enumerator.Current;
						aIuTCHxHmoCcGlYGMv();
						int num2;
						if (!mCuNUW1TU6F3YD04XB())
						{
							num2 = 1;
						}
						else
						{
							num2 = 3;
							if (1 == 0)
							{
								continue;
							}
						}
						while (true)
						{
							string text3;
							string text4;
							string text;
							switch (num2)
							{
							case 5:
								text3 = text2;
								goto IL_015a;
							default:
								text4 = text2;
								goto IL_024a;
							case 0:
							case 1:
								text2 = "";
								if (!(current.GroupTag != ""))
								{
									num2 = 4;
									continue;
								}
								text = text2 + odxtI4JlJJrScg7Mtm.AkUehurNQF(2648) + current.GroupTag + odxtI4JlJJrScg7Mtm.AkUehurNQF(2346);
								goto IL_02bc;
							case 4:
								text = text2;
								goto IL_02bc;
							case 6:
								break;
								IL_024a:
								text2 = text4;
								if (current.TvgShift != "")
								{
									text3 = text2 + odxtI4JlJJrScg7Mtm.AkUehurNQF(2726) + current.TvgShift + odxtI4JlJJrScg7Mtm.AkUehurNQF(2346);
									goto IL_015a;
								}
								num2 = 5;
								continue;
								IL_02bc:
								text2 = text;
								text2 = ((current.TvgLogo != "") ? (text2 + odxtI4JlJJrScg7Mtm.AkUehurNQF(2678) + current.TvgLogo + odxtI4JlJJrScg7Mtm.AkUehurNQF(2346)) : text2);
								if (current.TvgName != "")
								{
									text4 = text2 + odxtI4JlJJrScg7Mtm.AkUehurNQF(2702) + current.TvgName + (string)R0XZpWI3ekO850wSST(2346);
									goto IL_024a;
								}
								goto default;
								IL_015a:
								text2 = text3;
								text2 = (string)((current.AspectRatio != "") ? qasuxHK1J5ZoEu4i01(text2, odxtI4JlJJrScg7Mtm.AkUehurNQF(2752), current.AspectRatio, odxtI4JlJJrScg7Mtm.AkUehurNQF(2346)) : text2);
								text2 = (string)((current.Url_EPG != "") ? qasuxHK1J5ZoEu4i01(text2, odxtI4JlJJrScg7Mtm.AkUehurNQF(2784), current.Url_EPG, odxtI4JlJJrScg7Mtm.AkUehurNQF(2346)) : text2);
								kn2iJazlULREsneUBw(stringBuilder, odxtI4JlJJrScg7Mtm.AkUehurNQF(2806) + text2 + odxtI4JlJJrScg7Mtm.AkUehurNQF(2094) + current.Name);
								stringBuilder.AppendLine(current.URL);
								num2 = 6;
								if (0 == 0)
								{
									continue;
								}
								goto default;
							}
							break;
						}
					}
				}
				finally
				{
					if (enumerator != null)
					{
						jiPOcpmcnMYNWopEh8(enumerator);
					}
				}
				File.WriteAllText(fileName, (string)j9cIX6O3ShPbyxORjC(stringBuilder.ToString()));
				Veb1lbSTBrjW46egwV2(odxtI4JlJJrScg7Mtm.AkUehurNQF(2832), odxtI4JlJJrScg7Mtm.AkUehurNQF(2900), MessageBoxButton.OK, MessageBoxImage.Asterisk);
				num = 5;
				break;
			case 0:
			case 4:
				saveFileDialog = new SaveFileDialog();
				num = 1;
				break;
			case 7:
				return;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void O0EqB3Bkq()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		KerUmUSSY5Co2uUirha((Action)([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			try
			{
				IEnumerable<Channel> enumerable = K4PXmtmNN().Where([MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					return w.Status == Status.Online || w.Status == Status.Offline;
				}).Where([MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
				{
					while (false)
					{
						_ = ((object[])null)[0];
					}
					return !w.Sent;
				});
				if (enumerable.Count() > 0)
				{
					JsonData jsonData = new JsonData
					{
						Country = clpy4JeJMN(),
						UserAgent = SRdTt3Wsx()
					};
					using (IEnumerator<Channel> enumerator = enumerable.GetEnumerator())
					{
						while (BwGtU4SGEpWgHONsTXm(enumerator))
						{
							Channel current = enumerator.Current;
							_ = 1;
							int num;
							if (!mCuNUW1TU6F3YD04XB())
							{
								num = 2;
								if (1 == 0)
								{
									goto IL_00bb;
								}
							}
							else
							{
								num = 3;
								if (1 == 0)
								{
									continue;
								}
							}
							switch (num)
							{
							case 0:
							case 2:
								break;
							default:
								continue;
							}
							goto IL_00bb;
							IL_00bb:
							jsonData.Channels.Add(new JsonChannel
							{
								Name = current.Name,
								Server = current.Server,
								Url = current.URL,
								Status = current.Status.ToString()
							});
						}
					}
					string text = JsonConvert.SerializeObject((object)jsonData);
					text = Convert.ToBase64String(Encoding.UTF8.GetBytes(text.ToCharArray()));
					HttpWebRequest httpWebRequest = (HttpWebRequest)aWuSDHSb6XuJx3LwEae(VbxyCVgJrW);
					string text2 = (string)R0XZpWI3ekO850wSST(2982) + text;
					byte[] bytes = Encoding.UTF8.GetBytes(text2);
					m7ZGqwCU5rDs2EhKWb(httpWebRequest, SRdTt3Wsx());
					lbaKvqSUUqo2xmS0aas(httpWebRequest, R0XZpWI3ekO850wSST(2996));
					httpWebRequest.ContentType = odxtI4JlJJrScg7Mtm.AkUehurNQF(2390);
					httpWebRequest.ContentLength = text2.Length;
					using (Stream stream = httpWebRequest.GetRequestStream())
					{
						stream.Write(bytes, 0, bytes.Length);
					}
					oI2tJuSwIwveFygwK16(new StreamReader(httpWebRequest.GetResponse().GetResponseStream()));
					IEnumerator<Channel> enumerator2 = enumerable.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							enumerator2.Current.Sent = true;
						}
						return;
					}
					finally
					{
						if (enumerator2 != null)
						{
							jiPOcpmcnMYNWopEh8(enumerator2);
						}
					}
				}
			}
			catch
			{
			}
		}));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void qcr769cM4()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		i7rPnXAwS();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void N4MQra7lO()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			IEnumerable<Channel> enumerable = K4PXmtmNN().Where([MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
			{
				while (false)
				{
					_ = ((object[])null)[0];
				}
				return w.Status == Status.Online || w.Status == Status.Offline;
			}).Where([MethodImpl(MethodImplOptions.NoInlining)] (Channel w) =>
			{
				while (false)
				{
					_ = ((object[])null)[0];
				}
				return !w.Sent;
			});
			if (enumerable.Count() <= 0)
			{
				return;
			}
			JsonData jsonData = new JsonData
			{
				Country = clpy4JeJMN(),
				UserAgent = SRdTt3Wsx()
			};
			using (IEnumerator<Channel> enumerator = enumerable.GetEnumerator())
			{
				while (BwGtU4SGEpWgHONsTXm(enumerator))
				{
					Channel current = enumerator.Current;
					_ = 1;
					int num;
					if (!mCuNUW1TU6F3YD04XB())
					{
						num = 2;
						if (1 == 0)
						{
							goto IL_00bb;
						}
					}
					else
					{
						num = 3;
						if (1 == 0)
						{
							continue;
						}
					}
					switch (num)
					{
					case 0:
					case 2:
						break;
					default:
						continue;
					}
					goto IL_00bb;
					IL_00bb:
					jsonData.Channels.Add(new JsonChannel
					{
						Name = current.Name,
						Server = current.Server,
						Url = current.URL,
						Status = current.Status.ToString()
					});
				}
			}
			string text = JsonConvert.SerializeObject((object)jsonData);
			text = Convert.ToBase64String(Encoding.UTF8.GetBytes(text.ToCharArray()));
			HttpWebRequest httpWebRequest = (HttpWebRequest)aWuSDHSb6XuJx3LwEae(VbxyCVgJrW);
			string text2 = (string)R0XZpWI3ekO850wSST(2982) + text;
			byte[] bytes = Encoding.UTF8.GetBytes(text2);
			m7ZGqwCU5rDs2EhKWb(httpWebRequest, SRdTt3Wsx());
			lbaKvqSUUqo2xmS0aas(httpWebRequest, R0XZpWI3ekO850wSST(2996));
			httpWebRequest.ContentType = odxtI4JlJJrScg7Mtm.AkUehurNQF(2390);
			httpWebRequest.ContentLength = text2.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			oI2tJuSwIwveFygwK16(new StreamReader(httpWebRequest.GetResponse().GetResponseStream()));
			IEnumerator<Channel> enumerator2 = enumerable.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					enumerator2.Current.Sent = true;
				}
			}
			finally
			{
				if (enumerator2 != null)
				{
					jiPOcpmcnMYNWopEh8(enumerator2);
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool aIuTCHxHmoCcGlYGMv()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool mCuNUW1TU6F3YD04XB()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object R0XZpWI3ekO850wSST(int P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return odxtI4JlJJrScg7Mtm.AkUehurNQF(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void n9bV5hgOmbaJqN0M0x()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void THaii6M2Wl73q2Xria(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		P_0._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object FxdfnZui889PqmyA03(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((WebClient)P_0).DownloadString((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object mWtYUJamOswSICGGaN(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((string)P_0).ToUpper();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object CEo7UeLedFxwZ0OfjE(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Regex)P_0).Matches((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object LiWRXiQI8u9h73dspF(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((IEnumerator)P_0).Current;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object f3IL7Ys72RF0UeYsmX(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Capture)P_0).Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object j9cIX6O3ShPbyxORjC(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((string)P_0).Trim();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void jiPOcpmcnMYNWopEh8(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((IDisposable)P_0).Dispose();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object yd1OjI3IsxdOUYpdUQ(object P_0, object P_1, object P_2)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((string)P_0).Replace((string)P_1, (string)P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static AsyncTaskMethodBuilder qhen5iNSeiv2M8Pa4y()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return AsyncTaskMethodBuilder.Create();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void m7ZGqwCU5rDs2EhKWb(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((HttpWebRequest)P_0).UserAgent = (string)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void hivHLQZ3WB6AabVjBf(object P_0, bool P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((HttpWebRequest)P_0).AllowAutoRedirect = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object c47BluP5RyAdWehunr(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((WebResponse)P_0).GetResponseStream();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int uKcUWS5df8Ol6mLfkw(object P_0, object P_1, int P_2, int P_3)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((TextReader)P_0).Read((char[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool qwELFm8n6rDunbbC42(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((string)P_0).Contains((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object ksxoEpqqu8SnP5efs9(object P_0, object P_1, object P_2)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (string)P_0 + (string)P_1 + (string)P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object qVUXKcAZSxtp44ft1j(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((FileDialog)P_0).FileName;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object qasuxHK1J5ZoEu4i01(object P_0, object P_1, object P_2, object P_3)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (string)P_0 + (string)P_1 + (string)P_2 + (string)P_3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object kn2iJazlULREsneUBw(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((StringBuilder)P_0).AppendLine((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MessageBoxResult Veb1lbSTBrjW46egwV2(object P_0, object P_1, MessageBoxButton P_2, MessageBoxImage P_3)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return MessageBox.Show((string)P_0, (string)P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object KerUmUSSY5Co2uUirha(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return Task.Run((Action)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool BwGtU4SGEpWgHONsTXm(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((IEnumerator)P_0).MoveNext();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object aWuSDHSb6XuJx3LwEae(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return WebRequest.Create((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void lbaKvqSUUqo2xmS0aas(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((WebRequest)P_0).Method = (string)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object oI2tJuSwIwveFygwK16(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((TextReader)P_0).ReadToEnd();
	}
}
