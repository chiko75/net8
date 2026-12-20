using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Win32;
using Tet9EVe2hjLaMPCwnR;
using h7TGI2V2DxS0jVUq1r;

namespace IPTV_Checker_2._0;

public class RegistryStore
{
	[CompilerGenerated]
	private string fX4enJHIF;

	[CompilerGenerated]
	private string USTJRhuUk;

	[CompilerGenerated]
	private int Nh4DnrTB9;

	[CompilerGenerated]
	private int yaGRPS4cL;

	[CompilerGenerated]
	private int wo64OLp9s;

	private string Ii1rl9f0U;

	public string UserAgent
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return fX4enJHIF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			fX4enJHIF = value;
		}
	}

	public string Vlc_Location
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return USTJRhuUk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			USTJRhuUk = value;
		}
	}

	public int Timeout
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return Nh4DnrTB9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			Nh4DnrTB9 = value;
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
			return yaGRPS4cL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			yaGRPS4cL = value;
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
			return wo64OLp9s;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			wo64OLp9s = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetFromRegistry(string name)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			return Registry.GetValue(Ii1rl9f0U, name, string.Empty).ToString();
		}
		catch
		{
			return string.Empty;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetRegistry(string name, string value)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			CUwtvwWNYxaPtT1d0A(Ii1rl9f0U, name, value);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RegistryStore()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 0;
		string fromRegistry4 = default;
		string fromRegistry = default;
		while (true)
		{
			string fromRegistry2;
			string fromRegistry3;
			switch (num)
			{
			case 2:
			case 9:
				yaGRPS4cL = 5;
				wo64OLp9s = 5;
				Ii1rl9f0U = odxtI4JlJJrScg7Mtm.AkUehurNQF(142);
				num = 5;
				continue;
			case 0:
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				num = 7;
				continue;
			case 4:
			{
				if (fromRegistry4 != string.Empty)
				{
					NumTries = int.Parse(fromRegistry4);
				}
				string fromRegistry5 = GetFromRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(314));
				if (fromRegistry5 != string.Empty)
				{
					NumThreads = int.Parse(fromRegistry5);
					num = 10;
					continue;
				}
				return;
			}
			case 1:
			case 6:
				UserAgent = fromRegistry;
				goto IL_00ac;
			case 8:
				fromRegistry = GetFromRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(224));
				if (fromRegistry != string.Empty)
				{
					goto case 1;
				}
				goto IL_00ac;
			case 3:
				Vlc_Location = OAMyB5iwn();
				goto case 8;
			default:
				num = 8;
				continue;
			case 7:
				fX4enJHIF = odxtI4JlJJrScg7Mtm.AkUehurNQF(0);
				USTJRhuUk = string.Empty;
				Nh4DnrTB9 = 5;
				gU6WCUkIOBPSmZoKLF();
				if (!Cw6LQww3FARQr4dbfv())
				{
					num = 1;
					if (true)
					{
						continue;
					}
					goto case 3;
				}
				num = 9;
				if (!gU6WCUkIOBPSmZoKLF())
				{
					continue;
				}
				break;
			case 5:
				break;
			case 10:
				return;
				IL_00ac:
				fromRegistry2 = GetFromRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(248));
				if (fromRegistry2 != string.Empty)
				{
					Vlc_Location = fromRegistry2;
				}
				fromRegistry3 = GetFromRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(276));
				if (FoRU2KYcvX311GABI0(fromRegistry3, string.Empty))
				{
					Timeout = int.Parse(fromRegistry3);
				}
				fromRegistry4 = GetFromRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(294));
				num = 4;
				if (0 == 0)
				{
					continue;
				}
				goto case 8;
			}
			base._002Ector();
			num = 3;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string OAMyB5iwn()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		if (MJQ6Fj0myEmXpdeaYY(odxtI4JlJJrScg7Mtm.AkUehurNQF(338)))
		{
			return odxtI4JlJJrScg7Mtm.AkUehurNQF(338);
		}
		return string.Empty;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SaveToRegistry()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 0;
		if (false)
		{
			goto IL_001a;
		}
		goto IL_00cb;
		IL_001a:
		SetRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(224), UserAgent.Trim());
		_ = 0;
		if (Cw6LQww3FARQr4dbfv())
		{
			num = 4;
			if (gU6WCUkIOBPSmZoKLF())
			{
			}
		}
		else
		{
			num = 2;
		}
		goto IL_00cb;
		IL_00cb:
		while (true)
		{
			switch (num)
			{
			case 0:
				break;
			default:
				SetRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(294), NumTries.ToString());
				SetRegistry(odxtI4JlJJrScg7Mtm.AkUehurNQF(314), NumThreads.ToString());
				num = 6;
				continue;
			case 5:
				SetRegistry((string)lA6VAdpIyqHf3Bug2F(276), Timeout.ToString());
				goto default;
			case 1:
			case 4:
				SetRegistry((string)lA6VAdpIyqHf3Bug2F(248), Vlc_Location.Trim());
				num = 5;
				continue;
			case 6:
				return;
			}
			break;
		}
		goto IL_001a;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool Cw6LQww3FARQr4dbfv()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool gU6WCUkIOBPSmZoKLF()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void CUwtvwWNYxaPtT1d0A(object P_0, object P_1, object P_2)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		Registry.SetValue((string)P_0, (string)P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool FoRU2KYcvX311GABI0(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (string)P_0 != (string)P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool MJQ6Fj0myEmXpdeaYY(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return File.Exists((string)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object lA6VAdpIyqHf3Bug2F(int P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return odxtI4JlJJrScg7Mtm.AkUehurNQF(P_0);
	}
}
