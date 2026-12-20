using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Tet9EVe2hjLaMPCwnR;
using v0o9IVmskD3byIlrtX;

namespace MdmpZcwT3niIfrmG1j;

internal class cp4jIrSu720sdJLS2l
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module mWGetd1lSS;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void SnCAtUll7WI3q(int typemdt)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 4;
		if (!XXgbouGdpgKbuuoJXr3())
		{
		}
		FieldInfo fieldInfo = default;
		Type type = default;
		MethodInfo method = default;
		int num2 = default;
		FieldInfo[] fields = default;
		while (true)
		{
			switch (num)
			{
			case 2:
			case 3:
				CaiKG3GRMgypBHUcco0(fieldInfo, null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
				num2++;
				goto case 5;
			default:
				num = 5;
				break;
			case 0:
			case 1:
				fields = type.GetFields();
				num2 = 0;
				goto case 5;
			case 5:
				if (num2 < fields.Length)
				{
					fieldInfo = fields[num2];
					method = (MethodInfo)nx4CNjGnSLRE1pWF8R2(mWGetd1lSS, fieldInfo.MetadataToken + 100663296);
					goto case 2;
				}
				num = 6;
				break;
			case 4:
				type = mWGetd1lSS.ResolveType(33554432 + typemdt);
				XXgbouGdpgKbuuoJXr3();
				num = ((!bN6QDXGfaKQvyOEpTdT()) ? 3 : 0);
				break;
			case 6:
				return;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public cp4jIrSu720sdJLS2l()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static cp4jIrSu720sdJLS2l()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
		mWGetd1lSS = (Module)rM3uQNG6x63ilcyLTHF(Type.GetTypeFromHandle(O9Kkf1IGdjfOR7Bcfn.P59AtU4hk32Xi(33554459)).Assembly);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object nx4CNjGnSLRE1pWF8R2(object P_0, int P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Module)P_0).ResolveMethod(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void CaiKG3GRMgypBHUcco0(object P_0, object P_1, object P_2)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((FieldInfo)P_0).SetValue(P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool bN6QDXGfaKQvyOEpTdT()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool XXgbouGdpgKbuuoJXr3()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object rM3uQNG6x63ilcyLTHF(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Assembly)P_0).ManifestModule;
	}
}
