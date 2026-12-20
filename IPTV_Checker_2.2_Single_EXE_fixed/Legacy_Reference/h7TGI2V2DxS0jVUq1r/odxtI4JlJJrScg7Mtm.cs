using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Tet9EVe2hjLaMPCwnR;
using v0o9IVmskD3byIlrtX;

namespace h7TGI2V2DxS0jVUq1r;

internal class odxtI4JlJJrScg7Mtm
{
	internal class FRg4qSQrw4lulFyH6r : Attribute
	{
		internal class yLixDiBrB16qVncl2X<Nyny1gxGK9uHa2aONA>
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			public yLixDiBrB16qVncl2X()
			{
				while (false)
				{
					_ = ((object[])null)[0];
				}
				tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
				base._002Ector();
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			internal static bool lci06vGJ7Ngdjk7mjxb()
			{
				while (false)
				{
					_ = ((object[])null)[0];
				}
				return true;
			}

			[MethodImpl(MethodImplOptions.NoInlining)]
			internal static bool L18vBNG9BjJ0Q315NRg()
			{
				while (false)
				{
					_ = ((object[])null)[0];
				}
				return false;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[FRg4qSQrw4lulFyH6r(typeof(yLixDiBrB16qVncl2X<object>[]))]
		public FRg4qSQrw4lulFyH6r(object P_0)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			bnUnrKGcjKadDQu191P();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void bnUnrKGcjKadDQu191P()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
		}
	}

	internal class q0sLk5OmSGymIEqYfj
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
		internal static void ce4DmfsmSrOT856tDgfrkMb()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			if ((string)zReLIkGBATwBjDDgQtf(WkhEtOG4HeeePK5KBbd(aYKJJtdxgh.GetName().GetPublicKeyToken()), AkUehurNQF(4168)) != AkUehurNQF(4174))
			{
				while (true)
				{
					ce4DmfsmSrOT856tDgfrkMb();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
		internal static string BeDJieM17W(string P_0, string P_1)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			byte[] bytes = Encoding.Unicode.GetBytes(P_0);
			byte[] array = bytes;
			byte[] array2 = new byte[32];
			MMCd6UGXiogju8iQyD0(array2, __ldtoken(_003CPrivateImplementationDetails_003E_007B3818CCCB_002D3445_002D4D71_002D93B2_002D4DEA6FDCE667_007D._0024_0024method0x6000039_002D1));
			byte[] key = array2;
			byte[] iV = YOXe5A9wqV((byte[])gFnD4pGr20kB7l3AS7a(Encoding.Unicode, P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = (SymmetricAlgorithm)NBOwmiGj5cea73pyU4R();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			FOUmU7GlBaynlvkCcQ7(cryptoStream);
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public q0sLk5OmSGymIEqYfj()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			tFSyOGT9HXmPBipV8X.whJAtUlzKIlg3();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object WkhEtOG4HeeePK5KBbd(object P_0)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return Convert.ToBase64String((byte[])P_0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object zReLIkGBATwBjDDgQtf(object P_0, object P_1)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return BeDJieM17W((string)P_0, (string)P_1);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void MMCd6UGXiogju8iQyD0(object P_0, RuntimeFieldHandle P_1)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			RuntimeHelpers.InitializeArray((Array)P_0, P_1);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object gFnD4pGr20kB7l3AS7a(object P_0, object P_1)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return ((Encoding)P_0).GetBytes((string)P_1);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object NBOwmiGj5cea73pyU4R()
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			return PhPeVHAkrU();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void FOUmU7GlBaynlvkCcQ7(object P_0)
		{
			while (false)
			{
				_ = ((object[])null)[0];
			}
			((Stream)P_0).Close();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint HpSqqSbggOCRTHM83d(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr jEZVW8ltIiMH1bsdg2();

	internal struct uV7q2Hd5FMChXncU82
	{
		internal bool s3rJfmAncG;

		internal byte[] QjeJt73dT0;
	}

	[Flags]
	private enum DiFkvvKR9JlsETFe8Z
	{

	}

	private static bool m6WJePaPbI;

	private static Assembly aYKJJtdxgh;

	private static uint[] UltJDxQqRK;

	private static int JscJWbDq56;

	private static int ieOJY0m33X;

	private static int TmuJoUVUWN;

	private static IntPtr k6DJPDJNtc;

	[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
	private static bool OD3JFuNEM8;

	private static bool rNRJxSu1mg;

	private static bool B4nJRYJFsq;

	internal static HpSqqSbggOCRTHM83d MR6JNnRMt6;

	private static bool tC1Jgf6Rh0;

	private static byte[] tYeJrxWWAv;

	private static byte[] odnJBw2oQn;

	private static IntPtr gq5JIspvdr;

	internal static HpSqqSbggOCRTHM83d fwbJMa9dsY;

	internal static Hashtable utwJObVcP1;

	private static IntPtr su0JGoifHO;

	private static bool L64J4nKl5K;

	private static object RW4JdP3iN2;

	private static byte[] B1qJUnNeZn;

	private static byte[] TZOJaJCpEN;

	private static SortedList Ib8JSPCvUL;

	private static long M8wJLtyNnX;

	private static bool cBvJuBBN0o;

	private static int[] NA5JmVxM7u;

	private static long WfwJAtysSu;

	private static int pwhJCPl87L;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static odxtI4JlJJrScg7Mtm()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		m6WJePaPbI = false;
		aYKJJtdxgh = Type.GetTypeFromHandle(O9Kkf1IGdjfOR7Bcfn.P59AtU4hk32Xi(33554461)).Assembly;
		UltJDxQqRK = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		B4nJRYJFsq = false;
		L64J4nKl5K = false;
		tYeJrxWWAv = new byte[0];
		odnJBw2oQn = new byte[0];
		B1qJUnNeZn = new byte[0];
		TZOJaJCpEN = new byte[0];
		su0JGoifHO = IntPtr.Zero;
		gq5JIspvdr = IntPtr.Zero;
		RW4JdP3iN2 = new string[0];
		NA5JmVxM7u = new int[0];
		JscJWbDq56 = 1;
		tC1Jgf6Rh0 = false;
		Ib8JSPCvUL = new SortedList();
		pwhJCPl87L = 0;
		M8wJLtyNnX = 0L;
		fwbJMa9dsY = null;
		MR6JNnRMt6 = null;
		WfwJAtysSu = 0L;
		ieOJY0m33X = 0;
		cBvJuBBN0o = false;
		rNRJxSu1mg = false;
		TmuJoUVUWN = 0;
		k6DJPDJNtc = IntPtr.Zero;
		OD3JFuNEM8 = false;
		utwJObVcP1 = new Hashtable();
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JQTAtUl4VtYPE()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] MHlekqdqrw(byte[] P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		uint[] array = new uint[16];
		int num = 448 - P_0.Length * 8 % 512;
		uint num2 = (uint)((num + 512) % 512);
		if (num2 == 0)
		{
			num2 = 512u;
		}
		uint num3 = (uint)(P_0.Length + num2 / 8 + 8);
		ulong num4 = (ulong)P_0.Length * 8uL;
		byte[] array2 = new byte[num3];
		for (int i = 0; i < P_0.Length; i++)
		{
			array2[i] = P_0[i];
		}
		array2[P_0.Length] |= 128;
		for (int num5 = 8; num5 > 0; num5--)
		{
			array2[num3 - num5] = (byte)((num4 >> (8 - num5) * 8) & 0xFF);
		}
		uint num6 = (uint)(array2.Length * 8) / 32u;
		uint num7 = 1732584193u;
		uint num8 = 4023233417u;
		uint num9 = 2562383102u;
		uint num10 = 271733878u;
		for (uint num11 = 0u; num11 < num6 / 16; num11++)
		{
			uint num12 = num11 << 6;
			for (uint num13 = 0u; num13 < 61; num13 += 4)
			{
				array[num13 >> 2] = (uint)((array2[num12 + (num13 + 3)] << 24) | (array2[num12 + (num13 + 2)] << 16) | (array2[num12 + (num13 + 1)] << 8) | array2[num12 + num13]);
			}
			uint num14 = num7;
			uint num15 = num8;
			uint num16 = num9;
			uint num17 = num10;
			aIFe0G39sl(ref num7, num8, num9, num10, 0u, 7, 1u, array);
			aIFe0G39sl(ref num10, num7, num8, num9, 1u, 12, 2u, array);
			aIFe0G39sl(ref num9, num10, num7, num8, 2u, 17, 3u, array);
			aIFe0G39sl(ref num8, num9, num10, num7, 3u, 22, 4u, array);
			aIFe0G39sl(ref num7, num8, num9, num10, 4u, 7, 5u, array);
			aIFe0G39sl(ref num10, num7, num8, num9, 5u, 12, 6u, array);
			aIFe0G39sl(ref num9, num10, num7, num8, 6u, 17, 7u, array);
			aIFe0G39sl(ref num8, num9, num10, num7, 7u, 22, 8u, array);
			aIFe0G39sl(ref num7, num8, num9, num10, 8u, 7, 9u, array);
			aIFe0G39sl(ref num10, num7, num8, num9, 9u, 12, 10u, array);
			aIFe0G39sl(ref num9, num10, num7, num8, 10u, 17, 11u, array);
			aIFe0G39sl(ref num8, num9, num10, num7, 11u, 22, 12u, array);
			aIFe0G39sl(ref num7, num8, num9, num10, 12u, 7, 13u, array);
			aIFe0G39sl(ref num10, num7, num8, num9, 13u, 12, 14u, array);
			aIFe0G39sl(ref num9, num10, num7, num8, 14u, 17, 15u, array);
			aIFe0G39sl(ref num8, num9, num10, num7, 15u, 22, 16u, array);
			ddqeqXBiBr(ref num7, num8, num9, num10, 1u, 5, 17u, array);
			ddqeqXBiBr(ref num10, num7, num8, num9, 6u, 9, 18u, array);
			ddqeqXBiBr(ref num9, num10, num7, num8, 11u, 14, 19u, array);
			ddqeqXBiBr(ref num8, num9, num10, num7, 0u, 20, 20u, array);
			ddqeqXBiBr(ref num7, num8, num9, num10, 5u, 5, 21u, array);
			ddqeqXBiBr(ref num10, num7, num8, num9, 10u, 9, 22u, array);
			ddqeqXBiBr(ref num9, num10, num7, num8, 15u, 14, 23u, array);
			ddqeqXBiBr(ref num8, num9, num10, num7, 4u, 20, 24u, array);
			ddqeqXBiBr(ref num7, num8, num9, num10, 9u, 5, 25u, array);
			ddqeqXBiBr(ref num10, num7, num8, num9, 14u, 9, 26u, array);
			ddqeqXBiBr(ref num9, num10, num7, num8, 3u, 14, 27u, array);
			ddqeqXBiBr(ref num8, num9, num10, num7, 8u, 20, 28u, array);
			ddqeqXBiBr(ref num7, num8, num9, num10, 13u, 5, 29u, array);
			ddqeqXBiBr(ref num10, num7, num8, num9, 2u, 9, 30u, array);
			ddqeqXBiBr(ref num9, num10, num7, num8, 7u, 14, 31u, array);
			ddqeqXBiBr(ref num8, num9, num10, num7, 12u, 20, 32u, array);
			hSte7sL4NK(ref num7, num8, num9, num10, 5u, 4, 33u, array);
			hSte7sL4NK(ref num10, num7, num8, num9, 8u, 11, 34u, array);
			hSte7sL4NK(ref num9, num10, num7, num8, 11u, 16, 35u, array);
			hSte7sL4NK(ref num8, num9, num10, num7, 14u, 23, 36u, array);
			hSte7sL4NK(ref num7, num8, num9, num10, 1u, 4, 37u, array);
			hSte7sL4NK(ref num10, num7, num8, num9, 4u, 11, 38u, array);
			hSte7sL4NK(ref num9, num10, num7, num8, 7u, 16, 39u, array);
			hSte7sL4NK(ref num8, num9, num10, num7, 10u, 23, 40u, array);
			hSte7sL4NK(ref num7, num8, num9, num10, 13u, 4, 41u, array);
			hSte7sL4NK(ref num10, num7, num8, num9, 0u, 11, 42u, array);
			hSte7sL4NK(ref num9, num10, num7, num8, 3u, 16, 43u, array);
			hSte7sL4NK(ref num8, num9, num10, num7, 6u, 23, 44u, array);
			hSte7sL4NK(ref num7, num8, num9, num10, 9u, 4, 45u, array);
			hSte7sL4NK(ref num10, num7, num8, num9, 12u, 11, 46u, array);
			hSte7sL4NK(ref num9, num10, num7, num8, 15u, 16, 47u, array);
			hSte7sL4NK(ref num8, num9, num10, num7, 2u, 23, 48u, array);
			T4leQUq3kG(ref num7, num8, num9, num10, 0u, 6, 49u, array);
			T4leQUq3kG(ref num10, num7, num8, num9, 7u, 10, 50u, array);
			T4leQUq3kG(ref num9, num10, num7, num8, 14u, 15, 51u, array);
			T4leQUq3kG(ref num8, num9, num10, num7, 5u, 21, 52u, array);
			T4leQUq3kG(ref num7, num8, num9, num10, 12u, 6, 53u, array);
			T4leQUq3kG(ref num10, num7, num8, num9, 3u, 10, 54u, array);
			T4leQUq3kG(ref num9, num10, num7, num8, 10u, 15, 55u, array);
			T4leQUq3kG(ref num8, num9, num10, num7, 1u, 21, 56u, array);
			T4leQUq3kG(ref num7, num8, num9, num10, 8u, 6, 57u, array);
			T4leQUq3kG(ref num10, num7, num8, num9, 15u, 10, 58u, array);
			T4leQUq3kG(ref num9, num10, num7, num8, 6u, 15, 59u, array);
			T4leQUq3kG(ref num8, num9, num10, num7, 13u, 21, 60u, array);
			T4leQUq3kG(ref num7, num8, num9, num10, 4u, 6, 61u, array);
			T4leQUq3kG(ref num10, num7, num8, num9, 11u, 10, 62u, array);
			T4leQUq3kG(ref num9, num10, num7, num8, 2u, 15, 63u, array);
			T4leQUq3kG(ref num8, num9, num10, num7, 9u, 21, 64u, array);
			num7 += num14;
			num8 += num15;
			num9 += num16;
			num10 += num17;
		}
		byte[] array3 = new byte[16];
		Array.Copy(BitConverter.GetBytes(num7), 0, array3, 0, 4);
		Array.Copy(BitConverter.GetBytes(num8), 0, array3, 4, 4);
		Array.Copy(BitConverter.GetBytes(num9), 0, array3, 8, 4);
		Array.Copy(BitConverter.GetBytes(num10), 0, array3, 12, 4);
		return array3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void aIFe0G39sl(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		P_0 = P_1 + G7Je9m0Ekn(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + UltJDxQqRK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ddqeqXBiBr(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		P_0 = P_1 + G7Je9m0Ekn(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + UltJDxQqRK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void hSte7sL4NK(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		P_0 = P_1 + G7Je9m0Ekn(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + UltJDxQqRK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void T4leQUq3kG(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		P_0 = P_1 + G7Je9m0Ekn(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + UltJDxQqRK[P_6 - 1], P_5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint G7Je9m0Ekn(uint P_0, ushort P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool bi8eptsXsJ()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		if (!B4nJRYJFsq)
		{
			LSLewlK7wV();
			B4nJRYJFsq = true;
		}
		return L64J4nKl5K;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static SymmetricAlgorithm PhPeVHAkrU()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (bi8eptsXsJ())
		{
			return new AesCryptoServiceProvider();
		}
		try
		{
			return new RijndaelManaged();
		}
		catch
		{
			return (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void LSLewlK7wV()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			L64J4nKl5K = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] YOXe5A9wqV(byte[] P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		if (!bi8eptsXsJ())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return MHlekqdqrw(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
	internal static bool tTseZkiGZM(int P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		if (odnJBw2oQn.Length == 0)
		{
			BinaryReader binaryReader = new BinaryReader(aYKJJtdxgh.GetManifestResourceStream("{11111-22222-20001-00000}"));
			binaryReader.BaseStream.Position = 0L;
			RSACryptoServiceProvider.UseMachineKeyStore = true;
			byte[] array = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
			byte[] rgbKey = new odxtI4JlJJrScg7Mtm().iXjen52eYP();
			byte[] array2 = new odxtI4JlJJrScg7Mtm().wD0eKE44wt();
			byte[] publicKeyToken = aYKJJtdxgh.GetName().GetPublicKeyToken();
			if (publicKeyToken != null && publicKeyToken.Length > 0)
			{
				array2[1] = publicKeyToken[0];
				array2[3] = publicKeyToken[1];
				array2[5] = publicKeyToken[2];
				array2[7] = publicKeyToken[3];
				array2[9] = publicKeyToken[4];
				array2[11] = publicKeyToken[5];
				array2[13] = publicKeyToken[6];
				array2[15] = publicKeyToken[7];
			}
			SymmetricAlgorithm symmetricAlgorithm = PhPeVHAkrU();
			symmetricAlgorithm.Mode = CipherMode.CBC;
			ICryptoTransform transform = symmetricAlgorithm.CreateDecryptor(rgbKey, array2);
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.FlushFinalBlock();
			odnJBw2oQn = memoryStream.ToArray();
			memoryStream.Close();
			cryptoStream.Close();
			binaryReader.Close();
		}
		if (tYeJrxWWAv.Length == 0)
		{
			tYeJrxWWAv = kQee1wAD30(Xf5eECkTjm(aYKJJtdxgh).ToString());
		}
		int num = 0;
		try
		{
			num = BitConverter.ToInt32(new byte[4]
			{
				odnJBw2oQn[P_0],
				odnJBw2oQn[P_0 + 1],
				odnJBw2oQn[P_0 + 2],
				odnJBw2oQn[P_0 + 3]
			}, 0);
		}
		catch
		{
		}
		try
		{
			if (tYeJrxWWAv[num] == 128)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static uint iXvevcKdtm(uint P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
	internal static string AkUehurNQF(int P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		int num = 146;
		if (false)
		{
			goto IL_001d;
		}
		goto IL_0f1e;
		IL_001d:
		int num2 = 137 + 23;
		int num3 = 164;
		goto IL_0f1a;
		IL_0f1e:
		int num38 = default;
		int num7 = default;
		byte[] array2 = default;
		int num13 = default;
		uint num15 = default;
		int num34 = default;
		int num20 = default;
		int num8 = default;
		uint num6 = default;
		byte[] array = default;
		int num14 = default;
		byte[] array6 = default;
		SymmetricAlgorithm symmetricAlgorithm = default;
		CryptoStream cryptoStream = default;
		int num37 = default;
		byte[] array7 = default;
		int num35 = default;
		uint num36 = default;
		byte[] array5 = default;
		uint num11 = default;
		byte[] array4 = default;
		int num17 = default;
		uint num10 = default;
		uint num19 = default;
		int num39 = default;
		int num16 = default;
		int num12 = default;
		uint num18 = default;
		byte[] array3 = default;
		BinaryReader binaryReader = default;
		MemoryStream memoryStream = default;
		ICryptoTransform transform = default;
		int num5 = default;
		uint num9 = default;
		while (true)
		{
			IL_0f1e_2:
			int num4 = num;
			while (true)
			{
				switch (num4)
				{
				case 109:
					break;
				case 299:
					goto IL_0036;
				case 182:
					goto IL_004e;
				case 360:
					num38++;
					num = 336;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 172;
				case 139:
					num7 = 113 + 23;
					num4 = 393;
					continue;
				case 53:
					num38 = 0;
					num4 = 315;
					continue;
				case 400:
					array2[27] = 106;
					num = 261;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 185;
				case 295:
					num13 = 76 - 22;
					num = 83;
					goto IL_0f1e_2;
				case 247:
					num15 = (uint)(num34 * 4);
					num = 332;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 125;
				case 125:
					array2[0] = 159;
					num4 = 303;
					continue;
				case 217:
					num20 = 0;
					num = 10;
					goto IL_0f1e_2;
				case 410:
					goto IL_0147;
				case 284:
					goto IL_0167;
				case 395:
					num8 = 147 - 61;
					num = 45;
					goto IL_0f1e_2;
				case 206:
					goto IL_01a3;
				case 288:
					num6 = 255u;
					num = 216;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 18;
				case 18:
					num13 = 198 - 66;
					num = 108;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 91;
				case 241:
					array2[28] = (byte)num13;
					num = 160;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 262;
				case 262:
					array2[10] = 70;
					num = 105;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 47;
				case 47:
					num8 = 226 - 75;
					num4 = 219;
					continue;
				case 296:
					array[15] = 102;
					goto case 209;
				case 265:
					num2 = 113 + 42;
					num = 245;
					goto IL_0f1e_2;
				case 49:
					array2[18] = 126;
					num4 = 70;
					continue;
				case 16:
					array2[17] = 143;
					num4 = 309;
					continue;
				case 157:
					array2[17] = 103;
					num = 242;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 214;
				case 293:
					num14 = array6.Length % 4;
					num3 = 382;
					goto IL_0f1a;
				case 107:
					array2[23] = 153;
					num4 = 215;
					continue;
				case 358:
					La90eHhxiod22HMGHg(symmetricAlgorithm, CipherMode.CBC);
					num = 11;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 177;
				case 177:
					array2[4] = 208;
					num = 213;
					goto IL_0f1e_2;
				case 4:
					array[12] = 157;
					num3 = 98;
					goto IL_0f1a;
				case 282:
					array2[24] = 248;
					num = 99;
					goto IL_0f1e_2;
				case 39:
					num13 = 41 + 1;
					num3 = 159;
					goto IL_0f1a;
				case 228:
					array[6] = (byte)num2;
					num = 206;
					goto IL_0f1e_2;
				case 242:
					num8 = 38 - 26;
					num = 197;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 23;
				case 23:
					array2[21] = (byte)num13;
					num = 253;
					goto IL_0f1e_2;
				case 285:
					array2[4] = (byte)num13;
					num3 = 177;
					goto IL_0f1a;
				case 57:
					array2[23] = 134;
					num = 340;
					goto IL_0f1e_2;
				case 316:
					num2 = 155 + 61;
					num4 = 58;
					continue;
				case 347:
					array[4] = 150;
					num3 = 142;
					goto IL_0f1a;
				case 147:
					num13 = 153 - 51;
					num3 = 173;
					goto IL_0f1a;
				case 238:
					array[0] = 87;
					num4 = 112;
					continue;
				case 234:
					array[6] = 137;
					num = 64;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 181;
				case 181:
					array2[16] = (byte)num13;
					num4 = 322;
					continue;
				case 292:
					array2[2] = 53;
					num = 359;
					goto IL_0f1e_2;
				case 208:
					UAooITmtrH6lNj4FET(cryptoStream);
					num = 134;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 216;
				case 216:
					num37 = 0;
					num3 = 42;
					goto IL_0f1a;
				case 48:
					array7[num35 + 1] = (byte)((num36 & 0xFF00) >> 8);
					num3 = 389;
					goto IL_0f1a;
				case 213:
					goto IL_0573;
				case 173:
					array2[14] = (byte)num13;
					num = 284;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 387;
				case 387:
					array2[3] = (byte)num13;
					num3 = 319;
					goto IL_0f1a;
				case 126:
					array2[25] = 100;
					num4 = 55;
					continue;
				case 322:
					num8 = 183 - 61;
					num = 313;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 128;
				case 128:
					array2[26] = (byte)num13;
					num4 = 174;
					continue;
				case 130:
					array2[30] = 160;
					num4 = 385;
					continue;
				case 111:
					num7 = 5 + 48;
					num4 = 251;
					continue;
				case 339:
					num13 = 147 - 49;
					num4 = 168;
					continue;
				case 334:
					array[14] = (byte)num7;
					num4 = 296;
					continue;
				case 36:
					array2[30] = 112;
					num3 = 130;
					goto IL_0f1a;
				case 161:
					array[3] = 130;
					num4 = 110;
					continue;
				case 162:
					array[1] = (byte)num7;
					num = 323;
					goto IL_0f1e_2;
				case 41:
					num8 = 198 - 66;
					num = 132;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 220;
				case 243:
					num8 = 76 + 95;
					num = 254;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 131;
				case 131:
					array[12] = (byte)num7;
					num4 = 176;
					continue;
				case 192:
					if (array5.Length > 0)
					{
						num = 172;
						goto IL_0f1e_2;
					}
					goto case 217;
				case 319:
					num13 = 3 + 114;
					num = 7;
					goto IL_0f1e_2;
				case 52:
					array7 = new byte[array6.Length];
					num = 312;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 388;
				case 388:
					num13 = 162 - 54;
					num3 = 275;
					goto IL_0f1a;
				case 361:
					array2[27] = 138;
					num = 144;
					goto IL_0f1e_2;
				case 226:
					num8 = 82 - 63;
					num4 = 224;
					continue;
				case 121:
					num8 = 215 - 71;
					num3 = 92;
					goto IL_0f1a;
				case 380:
					goto IL_07fd;
				case 35:
					num13 = 99 + 67;
					num4 = 1;
					continue;
				case 87:
					num13 = 244 - 81;
					num3 = 227;
					goto IL_0f1a;
				case 303:
					array2[0] = 50;
					num3 = 335;
					goto IL_0f1a;
				case 325:
					num11 <<= 8;
					num3 = 246;
					goto IL_0f1a;
				case 256:
					num8 = 55 + 42;
					num = 94;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 261;
				case 261:
					array2[28] = 107;
					num4 = 321;
					continue;
				case 298:
					array7[num35] = (byte)(num36 & 0xFF);
					num = 48;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 275;
				case 275:
					array2[9] = (byte)num13;
					num4 = 117;
					continue;
				case 246:
					goto IL_08e5;
				case 175:
					array2[2] = (byte)num13;
					num4 = 199;
					continue;
				case 110:
					num2 = 161 - 53;
					num = 267;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 36;
				case 37:
					array4 = array;
					num4 = 180;
					continue;
				case 276:
					array2[23] = (byte)num13;
					num3 = 129;
					goto IL_0f1a;
				case 402:
					array2[20] = 168;
					num = 295;
					goto IL_0f1e_2;
				case 32:
					num7 = 226 - 75;
					num = 136;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 369;
				case 142:
					array[4] = 3;
					num3 = 237;
					goto IL_0f1a;
				case 183:
					array2[8] = 52;
					num = 28;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 1;
				case 1:
					array2[29] = (byte)num13;
					num3 = 279;
					goto IL_0f1a;
				case 160:
					num8 = 128 - 42;
					num = 283;
					goto IL_0f1e_2;
				case 359:
					num8 = 78 + 111;
					num4 = 84;
					continue;
				case 202:
					B1qJUnNeZn = array7;
					num3 = 259;
					goto IL_0f1a;
				case 210:
					array = new byte[16];
					num4 = 238;
					continue;
				case 382:
					num17 = array6.Length / 4;
					num4 = 52;
					continue;
				case 99:
					num8 = 3 + 16;
					num3 = 363;
					goto IL_0f1a;
				case 93:
					array[1] = 152;
					num = 19;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 239;
				case 239:
					array2[12] = 157;
					num = 87;
					goto IL_0f1e_2;
				case 294:
					array2[7] = 178;
					num = 370;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 353;
				case 353:
					num10 = 0u;
					num = 314;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 301;
				case 301:
					num8 = 46 + 84;
					num4 = 30;
					continue;
				case 307:
					array2[28] = (byte)num13;
					num4 = 269;
					continue;
				case 309:
					array2[17] = 170;
					num3 = 157;
					goto IL_0f1a;
				case 204:
					num13 = 175 - 58;
					num = 289;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 118;
				case 118:
					array[11] = (byte)num7;
					num3 = 408;
					goto IL_0f1a;
				case 318:
					num13 = 47 + 63;
					num4 = 91;
					continue;
				case 146:
					if (B1qJUnNeZn.Length == 0)
					{
						num3 = 327;
						goto IL_0f1a;
					}
					goto case 259;
				case 331:
					array2[24] = 99;
					num = 282;
					goto IL_0f1e_2;
				case 119:
					array2[11] = (byte)num13;
					num = 226;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 61;
				case 61:
					array2[9] = (byte)num8;
					num3 = 388;
					goto IL_0f1a;
				case 406:
					num8 = 95 + 77;
					num3 = 141;
					goto IL_0f1a;
				case 167:
					array2[0] = (byte)num8;
					num = 43;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 71;
				case 71:
					num13 = 17 + 56;
					num = 186;
					goto IL_0f1e_2;
				case 84:
					array2[3] = (byte)num8;
					num = 407;
					goto IL_0f1e_2;
				case 75:
					num8 = 221 - 73;
					num3 = 306;
					goto IL_0f1a;
				case 174:
					num13 = 97 + 5;
					num4 = 116;
					continue;
				case 297:
					num10 = num19;
					num3 = 380;
					goto IL_0f1a;
				case 330:
					array[5] = 174;
					num = 316;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 392;
				case 392:
					array2[26] = (byte)num8;
					num3 = 401;
					goto IL_0f1a;
				case 38:
					array2[23] = (byte)num13;
					num3 = 243;
					goto IL_0f1a;
				case 195:
					num39++;
					num = 102;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 104;
				case 50:
					array[11] = 64;
					num4 = 66;
					continue;
				case 185:
					array[14] = 190;
					num = 222;
					goto IL_0f1e_2;
				case 166:
					num8 = 75 - 21;
					num3 = 371;
					goto IL_0f1a;
				case 381:
					array6 = B1qJUnNeZn;
					num = 293;
					goto IL_0f1e_2;
				case 7:
					array2[3] = (byte)num13;
					num3 = 20;
					goto IL_0f1a;
				case 364:
					num13 = 123 - 97;
					num = 411;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 363;
				case 363:
					array2[25] = (byte)num8;
					num4 = 78;
					continue;
				case 281:
					num15 = (uint)num35;
					num4 = 100;
					continue;
				case 335:
					num13 = 177 - 59;
					num4 = 231;
					continue;
				case 308:
					array[0] = (byte)num2;
					num = 59;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 258;
				case 258:
					array2[2] = (byte)num13;
					num4 = 278;
					continue;
				case 240:
					array[7] = (byte)num7;
					num3 = 264;
					goto IL_0f1a;
				case 78:
					num13 = 147 - 49;
					num3 = 397;
					goto IL_0f1a;
				case 14:
					array2[12] = 157;
					num3 = 405;
					goto IL_0f1a;
				case 91:
					array2[16] = (byte)num13;
					num4 = 0;
					continue;
				case 266:
					array2[28] = 194;
					goto case 69;
				default:
					num4 = 69;
					continue;
				case 253:
					num8 = 206 + 36;
					num4 = 299;
					continue;
				case 235:
					array2[5] = 120;
					num4 = 46;
					continue;
				case 227:
					array2[12] = (byte)num13;
					num3 = 121;
					goto IL_0f1a;
				case 20:
					array2[3] = 182;
					num4 = 40;
					continue;
				case 366:
					array[1] = 146;
					num3 = 93;
					goto IL_0f1a;
				case 17:
				case 63:
					if (num16 >= num17)
					{
						num3 = 202;
						goto IL_0f1a;
					}
					num34 = num16 % num12;
					num = 90;
					goto IL_0f1e_2;
				case 209:
				case 324:
					array[15] = 108;
					num = 205;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 397;
				case 397:
					array2[25] = (byte)num13;
					num = 126;
					goto IL_0f1e_2;
				case 349:
					if (num14 > 0)
					{
						num = 76;
						if (!HKj1Sci4802elFgR20())
						{
							goto IL_0f1e_2;
						}
						goto case 291;
					}
					goto IL_2cc2;
				case 149:
					array4[5] = array5[2];
					num = 386;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 74;
				case 74:
					array[13] = 181;
					num3 = 34;
					goto IL_0f1a;
				case 304:
					array2[31] = 146;
					num = 290;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 155;
				case 199:
					num13 = 124 + 58;
					num3 = 258;
					goto IL_0f1a;
				case 333:
					num13 = 246 - 82;
					num4 = 80;
					continue;
				case 352:
					array2[22] = (byte)num13;
					num3 = 86;
					goto IL_0f1a;
				case 362:
					array7[num35 + 3] = (byte)((num36 & 0xFF000000u) >> 24);
					num = 8;
					goto IL_0f1e_2;
				case 188:
					num8 = 215 + 38;
					num4 = 328;
					continue;
				case 367:
					array2[13] = 104;
					num = 374;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 34;
				case 34:
					array[13] = 165;
					num = 170;
					goto IL_0f1e_2;
				case 68:
					array[10] = (byte)num2;
					num4 = 310;
					continue;
				case 302:
					array2[16] = (byte)num13;
					num4 = 13;
					continue;
				case 5:
					num10 += num18;
					num = 104;
					goto IL_0f1e_2;
				case 86:
					num13 = 238 - 79;
					num3 = 276;
					goto IL_0f1a;
				case 198:
					array2[13] = (byte)num13;
					num3 = 367;
					goto IL_0f1a;
				case 356:
					num13 = 216 - 72;
					num3 = 355;
					goto IL_0f1a;
				case 148:
					array[8] = (byte)num7;
					num = 143;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 379;
				case 379:
					array2[17] = 126;
					num3 = 263;
					goto IL_0f1a;
				case 354:
					array3 = array2;
					num = 210;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 201;
				case 201:
					num8 = 126 - 34;
					num = 101;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 68;
				case 271:
					array[3] = 138;
					num3 = 260;
					goto IL_0f1a;
				case 384:
					array2[10] = (byte)num8;
					num3 = 18;
					goto IL_0f1a;
				case 96:
					array[6] = 97;
					num = 398;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 408;
				case 408:
					array[11] = 138;
					num3 = 50;
					goto IL_0f1a;
				case 44:
					array[0] = (byte)num7;
					num3 = 163;
					goto IL_0f1a;
				case 92:
					array2[12] = (byte)num8;
					num4 = 14;
					continue;
				case 207:
					array2[22] = 153;
					num4 = 291;
					continue;
				case 33:
					num7 = 30 + 16;
					num = 171;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 156;
				case 156:
					array2 = new byte[32];
					num = 346;
					goto IL_0f1e_2;
				case 164:
					array[10] = (byte)num2;
					num4 = 150;
					continue;
				case 211:
					num37 += 8;
					num3 = 342;
					goto IL_0f1a;
				case 153:
					array2[15] = (byte)num13;
					num4 = 201;
					continue;
				case 323:
					array[2] = 170;
					num = 111;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 165;
				case 165:
					Lx8N1aUlDC0h9IJMYt(mK2A4fs0u3T3FZCSkb(binaryReader), 0L);
					num4 = 410;
					continue;
				case 346:
					num8 = 72 + 15;
					num3 = 167;
					goto IL_0f1a;
				case 257:
					array[3] = 122;
					num3 = 155;
					goto IL_0f1a;
				case 218:
					array[8] = 48;
					num = 286;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 383;
				case 383:
					num15 = 0u;
					num = 341;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 3;
				case 3:
					array4[9] = array5[4];
					num = 221;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 260;
				case 260:
					num2 = 59 + 29;
					num = 229;
					goto IL_0f1e_2;
				case 54:
					num20++;
					num4 = 122;
					continue;
				case 376:
					num10 = 0u;
					num = 369;
					goto IL_0f1e_2;
				case 144:
					num8 = 146 - 48;
					num = 394;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 106;
				case 106:
					array2[20] = 104;
					num3 = 402;
					goto IL_0f1a;
				case 132:
					array2[5] = (byte)num8;
					num4 = 280;
					continue;
				case 21:
					array[1] = 154;
					num4 = 32;
					continue;
				case 411:
					array2[1] = (byte)num13;
					num4 = 244;
					continue;
				case 19:
					array[1] = 138;
					num = 21;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 69;
				case 69:
					num13 = 103 - 55;
					num3 = 115;
					goto IL_0f1a;
				case 315:
				case 336:
					goto IL_1c12;
				case 341:
					num16 = 0;
					num3 = 63;
					goto IL_0f1a;
				case 237:
					array[5] = 88;
					num3 = 193;
					goto IL_0f1a;
				case 191:
					array2[8] = 118;
					num3 = 365;
					goto IL_0f1a;
				case 30:
					array2[12] = (byte)num8;
					num = 140;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 97;
				case 97:
					num2 = 151 - 50;
					num4 = 22;
					continue;
				case 305:
					array[6] = (byte)num2;
					num3 = 96;
					goto IL_0f1a;
				case 272:
					array2[16] = (byte)num13;
					num = 318;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 247;
				case 249:
					array[7] = 148;
					num4 = 320;
					continue;
				case 155:
					array[3] = 158;
					num4 = 161;
					continue;
				case 348:
					array2[11] = 162;
					num = 287;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 185;
				case 2:
					array2[19] = 65;
					num4 = 395;
					continue;
				case 116:
					array2[26] = (byte)num13;
					num = 214;
					goto IL_0f1e_2;
				case 219:
					array2[11] = (byte)num8;
					num = 348;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 60;
				case 60:
					num13 = 176 - 58;
					num4 = 302;
					continue;
				case 176:
					num2 = 190 - 63;
					num = 182;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 280;
				case 280:
					num13 = 117 - 74;
					num3 = 255;
					goto IL_0f1a;
				case 214:
					array2[26] = 76;
					num3 = 361;
					goto IL_0f1a;
				case 186:
					array2[29] = (byte)num13;
					num = 188;
					goto IL_0f1e_2;
				case 40:
					num13 = 199 - 66;
					num = 285;
					goto IL_0f1e_2;
				case 13:
					num13 = 19 + 17;
					num = 272;
					goto IL_0f1e_2;
				case 179:
					array[8] = (byte)num2;
					num = 6;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 9;
				case 9:
					if (num14 > 0)
					{
						num = 133;
						goto IL_0f1e_2;
					}
					goto IL_33c4;
				case 101:
					array2[15] = (byte)num8;
					num = 145;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 0;
				case 0:
					array2[16] = 201;
					num = 379;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 251;
				case 251:
					array[2] = (byte)num7;
					num3 = 350;
					goto IL_0f1a;
				case 220:
					num7 = 212 - 70;
					num4 = 118;
					continue;
				case 88:
					array[13] = 199;
					num4 = 97;
					continue;
				case 401:
					num13 = 248 - 82;
					num = 128;
					goto IL_0f1e_2;
				case 268:
					array2[15] = 116;
					num = 338;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 26;
				case 26:
					if (P_0 != -1)
					{
						goto case 293;
					}
					num3 = 137;
					goto IL_0f1a;
				case 29:
					array2[20] = (byte)num8;
					num3 = 106;
					goto IL_0f1a;
				case 267:
					array[4] = (byte)num2;
					num3 = 347;
					goto IL_0f1a;
				case 90:
					num35 = num16 * 4;
					num = 247;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 8;
				case 8:
				case 95:
					num16++;
					num3 = 17;
					goto IL_0f1a;
				case 170:
					num7 = 227 - 75;
					num = 248;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 305;
				case 236:
					num13 = 172 - 57;
					num4 = 23;
					continue;
				case 365:
					array2[9] = 133;
					num = 187;
					goto IL_0f1e_2;
				case 58:
					array[5] = (byte)num2;
					num3 = 357;
					goto IL_0f1a;
				case 112:
					num2 = 60 + 21;
					num3 = 308;
					goto IL_0f1a;
				case 327:
					binaryReader = new BinaryReader((Stream)spedRXMPo6UEoIfFcj(aYKJJtdxgh, "uP8i1rAZuQ7ippg10w.3yk0naUN8rskc8mHwZ"));
					num4 = 165;
					continue;
				case 340:
					num13 = 121 + 67;
					num = 38;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 372;
				case 372:
					array4[13] = array5[6];
					num4 = 317;
					continue;
				case 396:
					array[8] = (byte)num7;
					num4 = 274;
					continue;
				case 391:
					array2[5] = 128;
					num3 = 333;
					goto IL_0f1a;
				case 51:
					num17++;
					num3 = 383;
					goto IL_0f1a;
				case 150:
					num7 = 70 + 2;
					num3 = 212;
					goto IL_0f1a;
				case 85:
					if (array5 != null)
					{
						num4 = 192;
						continue;
					}
					goto case 217;
				case 389:
					array7[num35 + 2] = (byte)((num36 & 0xFF0000) >> 16);
					num4 = 362;
					continue;
				case 154:
					array2[10] = 155;
					num4 = 273;
					continue;
				case 230:
					array2[10] = (byte)num8;
					num = 190;
					goto IL_0f1e_2;
				case 314:
				{
					uint num21 = num19;
					uint num22 = num19;
					uint num23 = 600105643u;
					uint num24 = 1557021666u;
					uint num25 = 1421509829u;
					uint num26 = 594247990u;
					uint num27 = num22;
					uint num28 = 133119854u;
					num26 ^= num24;
					uint num29 = num23 & 0xFF00FF;
					uint num30 = num23 & 0xFF00FF00u;
					num29 = ((num29 >> 8) | (num30 << 8)) ^ num25;
					num23 = (num23 >> 8) | (num23 << 24);
					uint num31 = num24 & 0x55555555;
					uint num32 = num24 & 0xAAAAAAAAu;
					num31 = ((num31 >> 1) | (num32 << 1)) + num26;
					num24 = (num24 >> 14) | (num24 << 18);
					num25 = (num26 - 1250528266) ^ 0x5E7BA256;
					ulong num33 = num26 * 1750271168;
					if (num33 == 0)
					{
						num33--;
					}
					num28 = (uint)(num28 * num28 % num33);
					num27 ^= num27 >> 3;
					num27 += num24;
					num27 ^= num27 >> 29;
					num27 += num25;
					num27 ^= num27 << 3;
					num27 += num28;
					num27 = (((num24 << 19) + num24) ^ num24) - num27;
					num19 = num21 + (uint)(double)num27;
					num = 297;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 59;
				}
				case 59:
					array[0] = 102;
					num3 = 33;
					goto IL_0f1a;
				case 286:
					num2 = 44 + 71;
					num4 = 179;
					continue;
				case 66:
					num7 = 216 - 72;
					num4 = 131;
					continue;
				case 129:
					array2[23] = 150;
					num4 = 57;
					continue;
				case 306:
					array2[21] = (byte)num8;
					num3 = 329;
					goto IL_0f1a;
				case 409:
					num8 = 143 - 47;
					num = 151;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 311;
				case 311:
					array2[19] = 117;
					num3 = 62;
					goto IL_0f1a;
				case 62:
					array2[19] = 99;
					num3 = 204;
					goto IL_0f1a;
				case 45:
					array2[19] = (byte)num8;
					num4 = 375;
					continue;
				case 83:
					array2[20] = (byte)num13;
					num3 = 75;
					goto IL_0f1a;
				case 135:
					array5 = (byte[])X0XyuaCLVb0EfPhQhI(Ncr5PM12mG2FnBoJnN(aYKJJtdxgh));
					num = 85;
					goto IL_0f1e_2;
				case 115:
					array2[28] = (byte)num13;
					num = 35;
					goto IL_0f1e_2;
				case 145:
					num13 = 9 + 76;
					num3 = 181;
					goto IL_0f1a;
				case 329:
					array2[21] = 157;
					num = 399;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 194;
				case 194:
					array[13] = 142;
					num = 88;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 374;
				case 374:
					array2[14] = 122;
					num3 = 147;
					goto IL_0f1a;
				case 371:
					array2[0] = (byte)num8;
					num = 252;
					goto IL_0f1e_2;
				case 342:
					goto IL_2530;
				case 80:
					array2[5] = (byte)num13;
					num = 235;
					goto IL_0f1e_2;
				case 140:
					array2[13] = 170;
					num3 = 81;
					goto IL_0f1a;
				case 221:
					array4[11] = array5[5];
					num3 = 372;
					goto IL_0f1a;
				case 264:
					num7 = 129 - 43;
					num3 = 396;
					goto IL_0f1a;
				case 390:
					num13 = 183 - 61;
					num3 = 368;
					goto IL_0f1a;
				case 291:
					num13 = 144 + 100;
					num3 = 352;
					goto IL_0f1a;
				case 138:
					array[15] = (byte)num2;
					num = 343;
					goto IL_0f1e_2;
				case 168:
					array2[6] = (byte)num13;
					num = 256;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 203;
				case 203:
					num13 = 163 + 60;
					num4 = 79;
					continue;
				case 152:
					array[9] = 108;
					num = 178;
					goto IL_0f1e_2;
				case 104:
					num39 = 0;
					num4 = 378;
					continue;
				case 70:
					num13 = 56 + 98;
					num = 103;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 215;
				case 215:
					array2[24] = 118;
					num = 331;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 399;
				case 399:
					array2[21] = 116;
					num4 = 236;
					continue;
				case 184:
					array2[30] = 159;
					num3 = 36;
					goto IL_0f1a;
				case 321:
					num13 = 19 + 93;
					num = 307;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 313;
				case 313:
					array2[16] = (byte)num8;
					num4 = 60;
					continue;
				case 171:
					array[0] = (byte)num7;
					num = 232;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 17;
				case 232:
					num7 = 197 - 65;
					num4 = 44;
					continue;
				case 320:
					num7 = 95 + 60;
					num = 240;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 55;
				case 55:
					num13 = 152 - 36;
					num = 277;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 235;
				case 103:
					array2[19] = (byte)num13;
					num = 311;
					goto IL_0f1e_2;
				case 43:
					array2[0] = 125;
					num3 = 125;
					goto IL_0f1a;
				case 250:
					array[3] = 117;
					num4 = 257;
					continue;
				case 98:
					array[12] = 68;
					num = 74;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 77;
				case 77:
					array[9] = 154;
					num3 = 233;
					goto IL_0f1a;
				case 355:
					array2[18] = (byte)num13;
					num3 = 24;
					goto IL_0f1a;
				case 386:
					array4[7] = array5[3];
					num4 = 3;
					continue;
				case 82:
					array2[22] = (byte)num8;
					num4 = 207;
					continue;
				case 300:
					array2[22] = 162;
					num4 = 345;
					continue;
				case 151:
					array2[1] = (byte)num8;
					num = 123;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 56;
				case 56:
				case 270:
					array[6] = (byte)num7;
					num3 = 234;
					goto IL_0f1a;
				case 357:
					num2 = 49 + 21;
					num3 = 305;
					goto IL_0f1a;
				case 123:
					array2[1] = 208;
					num = 364;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 200;
				case 200:
					array2[7] = 148;
					num3 = 203;
					goto IL_0f1a;
				case 12:
				case 404:
					num19 = num10;
					num = 353;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 10;
				case 10:
				case 122:
					if (num20 < array4.Length)
					{
						array3[num20] ^= array4[num20];
						num = 54;
						goto IL_0f1e_2;
					}
					num4 = 26;
					continue;
				case 223:
					array2[12] = (byte)num13;
					num4 = 301;
					continue;
				case 289:
					array2[19] = (byte)num13;
					num3 = 2;
					goto IL_0f1a;
				case 120:
					RR7ipejj2kY3eyktOI(memoryStream);
					num4 = 127;
					continue;
				case 127:
					RR7ipejj2kY3eyktOI(cryptoStream);
					num3 = 381;
					goto IL_0f1a;
				case 102:
				case 378:
					goto IL_29f1;
				case 274:
					array[8] = 114;
					num3 = 218;
					goto IL_0f1a;
				case 252:
					array2[1] = 134;
					num3 = 409;
					goto IL_0f1a;
				case 332:
					num18 = (uint)((array3[num15 + 3] << 24) | (array3[num15 + 2] << 16) | (array3[num15 + 1] << 8) | array3[num15]);
					num4 = 288;
					continue;
				case 229:
					array[3] = (byte)num2;
					num4 = 250;
					continue;
				case 393:
					array[10] = (byte)num7;
					num = 265;
					goto IL_0f1e_2;
				case 31:
					array2[14] = 34;
					num3 = 268;
					goto IL_0f1a;
				case 134:
					B1qJUnNeZn = (byte[])U3H0jwT4gj89bvr6Ou(memoryStream);
					num3 = 120;
					goto IL_0f1a;
				case 141:
					array2[26] = (byte)num8;
					num3 = 344;
					goto IL_0f1a;
				case 25:
					array2[27] = 179;
					num = 400;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 6;
				case 6:
					num7 = 69 + 108;
					num = 148;
					goto IL_0f1e_2;
				case 337:
					array4[3] = array5[1];
					num = 149;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 407;
				case 407:
					num13 = 155 - 51;
					num4 = 387;
					continue;
				case 248:
					array[13] = (byte)num7;
					num = 194;
					goto IL_0f1e_2;
				case 73:
					num13 = 27 + 17;
					num4 = 67;
					continue;
				case 133:
					num11 = 0u;
					num = 5;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 350;
				case 350:
					num2 = 153 - 61;
					num4 = 169;
					continue;
				case 343:
					array[15] = 223;
					num4 = 37;
					continue;
				case 94:
					array2[6] = (byte)num8;
					num4 = 158;
					continue;
				case 172:
					array4[1] = array5[0];
					num = 337;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 328;
				case 328:
					array2[29] = (byte)num8;
					num = 39;
					goto IL_0f1e_2;
				case 403:
					gadrPXPBbYFNksn2Se(cryptoStream, array6, 0, array6.Length);
					num = 208;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 124;
				case 394:
					array2[27] = (byte)num8;
					num = 25;
					goto IL_0f1e_2;
				case 405:
					num13 = 38 + 98;
					num = 223;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 351;
				case 351:
					cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
					num = 403;
					goto IL_0f1e_2;
				case 269:
					num13 = 132 - 44;
					num3 = 241;
					goto IL_0f1a;
				case 377:
					num6 <<= 8;
					num4 = 211;
					continue;
				case 190:
					array2[10] = 122;
					num3 = 262;
					goto IL_0f1a;
				case 28:
					array2[8] = 149;
					num4 = 72;
					continue;
				case 105:
					array2[10] = 100;
					num3 = 154;
					goto IL_0f1a;
				case 244:
					num13 = 176 - 58;
					num = 175;
					goto IL_0f1e_2;
				case 263:
					array2[17] = 148;
					num4 = 16;
					continue;
				case 233:
					num2 = 164 - 54;
					num3 = 68;
					goto IL_0f1a;
				case 143:
					array[9] = 140;
					num = 152;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 158;
				case 158:
					array2[6] = 142;
					num3 = 294;
					goto IL_0f1a;
				case 42:
					if (num16 == num17 - 1)
					{
						num = 9;
						goto IL_0f1e_2;
					}
					goto IL_33c4;
				case 27:
					num11 = 0u;
					num = 114;
					goto IL_0f1e_2;
				case 259:
					num5 = VO0ucO5SSOQXprGdsC(B1qJUnNeZn, P_0);
					num4 = 412;
					continue;
				case 163:
					array[0] = 65;
					num = 366;
					goto IL_0f1e_2;
				case 117:
					array2[9] = 144;
					num = 326;
					goto IL_0f1e_2;
				case 205:
					num2 = 136 - 45;
					num3 = 138;
					goto IL_0f1a;
				case 375:
					num8 = 57 + 109;
					num = 29;
					goto IL_0f1e_2;
				case 72:
					array2[8] = 48;
					num = 191;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 373;
				case 373:
					array2[31] = 89;
					num4 = 354;
					continue;
				case 255:
					array2[5] = (byte)num13;
					num3 = 339;
					goto IL_0f1a;
				case 15:
					array[5] = (byte)num2;
					num4 = 330;
					continue;
				case 277:
					array2[25] = (byte)num13;
					num = 406;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 224;
				case 224:
					array2[11] = (byte)num8;
					num3 = 239;
					goto IL_0f1a;
				case 189:
					zx8KQv2it280KEmyM0(binaryReader);
					num = 156;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 290;
				case 290:
					array2[31] = 96;
					num = 373;
					goto IL_0f1e_2;
				case 24:
					num8 = 104 + 91;
					num3 = 89;
					goto IL_0f1a;
				case 81:
					num13 = 94 + 93;
					num3 = 198;
					goto IL_0f1a;
				case 193:
					num2 = 171 - 57;
					num = 15;
					goto IL_0f1e_2;
				case 385:
					array2[30] = 81;
					num4 = 304;
					continue;
				case 100:
					num11 = (uint)((array6[num15 + 3] << 24) | (array6[num15 + 2] << 16) | (array6[num15 + 1] << 8) | array6[num15]);
					num4 = 12;
					continue;
				case 370:
					array2[7] = 154;
					num = 73;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 114;
				case 114:
					if (num14 > 0)
					{
						num3 = 51;
						goto IL_0f1a;
					}
					goto case 383;
				case 231:
					array2[0] = (byte)num13;
					num3 = 166;
					goto IL_0f1a;
				case 254:
					array2[23] = (byte)num8;
					num = 107;
					goto IL_0f1e_2;
				case 287:
					num13 = 216 - 72;
					num3 = 119;
					goto IL_0f1a;
				case 344:
					num8 = 45 + 6;
					num = 392;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 345;
				case 345:
					num8 = 91 + 61;
					num4 = 82;
					continue;
				case 197:
					array2[17] = (byte)num8;
					num4 = 356;
					continue;
				case 79:
					array2[7] = (byte)num13;
					num3 = 183;
					goto IL_0f1a;
				case 273:
					num8 = 106 - 23;
					num = 384;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 287;
				case 65:
					num7 = 128 + 49;
					num = 162;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 108;
				case 108:
					array2[11] = (byte)num13;
					num3 = 390;
					goto IL_0f1a;
				case 338:
					num13 = 135 - 45;
					num4 = 153;
					continue;
				case 326:
					num8 = 120 + 35;
					num4 = 230;
					continue;
				case 11:
					transform = (ICryptoTransform)j57VrHImrHjC7Cuysr(symmetricAlgorithm, array3, array4);
					num3 = 124;
					goto IL_0f1a;
				case 113:
					num8 = 167 - 55;
					num = 61;
					goto IL_0f1e_2;
				case 159:
					array2[30] = (byte)num13;
					num3 = 184;
					goto IL_0f1a;
				case 178:
					array[9] = 220;
					num = 77;
					goto IL_0f1e_2;
				case 317:
					array4[15] = array5[7];
					num = 217;
					if (!HKj1Sci4802elFgR20())
					{
						goto IL_0f1e_2;
					}
					goto case 169;
				case 169:
					array[2] = (byte)num2;
					num = 271;
					if (0 == 0)
					{
						goto IL_0f1e_2;
					}
					goto case 368;
				case 368:
					array2[11] = (byte)num13;
					num3 = 47;
					goto IL_0f1a;
				case 196:
					array2[29] = 124;
					num3 = 71;
					goto IL_0f1a;
				case 310:
					num2 = 25 + 31;
					num4 = 225;
					continue;
				case 180:
					eeeET0RRrfrRrv1RnH(array4);
					num = 135;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 225;
				case 225:
					array[10] = (byte)num2;
					num4 = 139;
					continue;
				case 46:
					array2[5] = 142;
					num3 = 41;
					goto IL_0f1a;
				case 67:
					array2[7] = (byte)num13;
					num = 200;
					goto IL_0f1e_2;
				case 278:
					array2[2] = 172;
					num4 = 292;
					continue;
				case 64:
					num2 = 86 + 101;
					num = 228;
					goto IL_0f1e_2;
				case 245:
					array[10] = (byte)num2;
					num3 = 109;
					goto IL_0f1a;
				case 312:
					num12 = array3.Length / 4;
					num = 376;
					if (fctKSXtbGF0a9pJd4k())
					{
						goto IL_0f1e_2;
					}
					goto case 178;
				case 279:
					array2[29] = 103;
					num4 = 196;
					continue;
				case 212:
					array[11] = (byte)num7;
					num = 220;
					goto IL_0f1e_2;
				case 76:
					num9 = num10 ^ num11;
					num = 53;
					goto IL_0f1e_2;
				case 283:
					array2[28] = (byte)num8;
					num = 266;
					goto IL_0f1e_2;
				case 187:
					array2[9] = 150;
					num3 = 113;
					goto IL_0f1a;
				case 369:
					num18 = 0u;
					num3 = 27;
					goto IL_0f1a;
				case 89:
					array2[18] = (byte)num8;
					num = 49;
					if (true)
					{
						goto IL_0f1e_2;
					}
					goto case 136;
				case 136:
					array[1] = (byte)num7;
					num4 = 65;
					continue;
				case 398:
					goto IL_3467;
				case 22:
					array[14] = (byte)num2;
					num = 185;
					goto IL_0f1e_2;
				case 222:
					num7 = 86 + 56;
					num4 = 334;
					continue;
				case 412:
					try
					{
						return (string)Vm791ISGPblEO50qQq(FjPJ1iFV8TFEAaj3J9(), B1qJUnNeZn, P_0 + 4, num5);
					}
					catch
					{
					}
					return "";
				case 137:
					symmetricAlgorithm = (SymmetricAlgorithm)JxCi8Vb7wW48her5uM();
					num3 = 358;
					goto IL_0f1a;
				case 124:
					{
						memoryStream = new MemoryStream();
						num4 = 351;
						continue;
					}
					IL_33c4:
					num10 += num18;
					num3 = 281;
					goto IL_0f1a;
				}
				break;
				IL_3467:
				num7 = 150 - 50;
				HKj1Sci4802elFgR20();
				if (!fctKSXtbGF0a9pJd4k())
				{
					num4 = 209;
					continue;
				}
				num = 56;
				goto IL_0f1e_2;
				IL_07fd:
				if (num16 == num17 - 1)
				{
					num3 = 349;
					goto IL_0f1a;
				}
				goto IL_2cc2;
				IL_0036:
				array2[21] = (byte)num8;
				num3 = 300;
				goto IL_0f1a;
				IL_29f1:
				if (num39 < num14)
				{
					if (num39 <= 0)
					{
						goto IL_08e5;
					}
					num3 = 325;
				}
				else
				{
					num3 = 404;
				}
				goto IL_0f1a;
				IL_2cc2:
				num36 = num10 ^ num11;
				num4 = 298;
				continue;
				IL_01a3:
				array[7] = 44;
				num3 = 249;
				goto IL_0f1a;
				IL_0167:
				array2[14] = 108;
				num3 = 31;
				goto IL_0f1a;
				IL_1c12:
				if (num38 < num14)
				{
					if (num38 > 0)
					{
						num3 = 377;
						goto IL_0f1a;
					}
					goto IL_2530;
				}
				num = 95;
				goto IL_0f1e_2;
				IL_0147:
				array6 = (byte[])LyjvmewL0MVTbxv52g(binaryReader, (int)w9Dkg0XwZ9LKYEQPdH(mK2A4fs0u3T3FZCSkb(binaryReader)));
				num3 = 189;
				goto IL_0f1a;
				IL_004e:
				array[12] = (byte)num2;
				num = 4;
				if (fctKSXtbGF0a9pJd4k())
				{
					goto IL_0f1e_2;
				}
				goto IL_0573;
				IL_0573:
				array2[4] = 64;
				num3 = 391;
				goto IL_0f1a;
				IL_2530:
				array7[num35 + num38] = (byte)((num9 & num6) >> num37);
				num4 = 360;
				continue;
				IL_08e5:
				num11 |= array6[array6.Length - (1 + num39)];
				num4 = 195;
			}
			break;
		}
		goto IL_001d;
		IL_0f1a:
		num = num3;
		goto IL_0f1e;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
	internal static string HdUe2lty5R(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		"{11111-22222-50001-00000}".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int MLve6eiCK7()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void rsMelvc7DO()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Delegate tA3eHvOhIa(IntPtr P_0, Type P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (Delegate)Type.GetTypeFromHandle(O9Kkf1IGdjfOR7Bcfn.P59AtU4hk32Xi(16777400)).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			Type.GetTypeFromHandle(O9Kkf1IGdjfOR7Bcfn.P59AtU4hk32Xi(16777261)),
			Type.GetTypeFromHandle(O9Kkf1IGdjfOR7Bcfn.P59AtU4hk32Xi(16777342))
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Xf5eECkTjm(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		try
		{
			if (File.Exists(((Assembly)P_0).Location))
			{
				return ((Assembly)P_0).Location;
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "")))
			{
				return ((Assembly)P_0).GetName().CodeBase.ToString().Replace("file:///", "");
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
				.ToString()))
			{
				return P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
					.ToString();
			}
		}
		catch
		{
		}
		return "";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
	private static byte[] kQee1wAD30(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		int num = 0;
		long length = fileStream.Length;
		int num2 = (int)length;
		byte[] array = new byte[num2];
		while (num2 > 0)
		{
			int num3 = fileStream.Read(array, num, num2);
			num += num3;
			num2 -= num3;
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[FRg4qSQrw4lulFyH6r(typeof(FRg4qSQrw4lulFyH6r.yLixDiBrB16qVncl2X<object>[]))]
	private static byte[] RuQej8bDYA(byte[] P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		MemoryStream memoryStream = new MemoryStream();
		SymmetricAlgorithm symmetricAlgorithm = PhPeVHAkrU();
		symmetricAlgorithm.Key = new byte[32]
		{
			224, 75, 1, 223, 87, 43, 57, 80, 192, 21,
			10, 107, 73, 226, 208, 60, 53, 163, 7, 170,
			230, 114, 241, 42, 212, 19, 86, 82, 71, 17,
			174, 75
		};
		symmetricAlgorithm.IV = new byte[16]
		{
			121, 99, 54, 188, 155, 222, 18, 124, 32, 180,
			7, 130, 128, 184, 182, 47
		};
		CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		return memoryStream.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] Xx3ecdaNB7()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] PfneTrcpYF()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] wD0eKE44wt()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-20001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] iXjen52eYP()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-20001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] myae35GP7G()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-30001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] QKWe8JhqHy()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-30001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] xpCeb6RlBE()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-40001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] HKuezjOg4r()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-40001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] n6YJsXrXvR()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-50001-00001}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal byte[] dYFJyJOid3()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = "{11111-22222-50001-00002}";
		if (text.Length > 0)
		{
			return new byte[2] { 1, 2 };
		}
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public odxtI4JlJJrScg7Mtm()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object spedRXMPo6UEoIfFcj(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object mK2A4fs0u3T3FZCSkb(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((BinaryReader)P_0).BaseStream;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void Lx8N1aUlDC0h9IJMYt(object P_0, long P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long w9Dkg0XwZ9LKYEQPdH(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Stream)P_0).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object LyjvmewL0MVTbxv52g(object P_0, int P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void zx8KQv2it280KEmyM0(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((BinaryReader)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void eeeET0RRrfrRrv1RnH(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		Array.Reverse((Array)P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Ncr5PM12mG2FnBoJnN(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object X0XyuaCLVb0EfPhQhI(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((AssemblyName)P_0).GetPublicKeyToken();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object JxCi8Vb7wW48her5uM()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return PhPeVHAkrU();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void La90eHhxiod22HMGHg(object P_0, CipherMode P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object j57VrHImrHjC7Cuysr(object P_0, object P_1, object P_2)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[])P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void gadrPXPBbYFNksn2Se(object P_0, object P_1, int P_2, int P_3)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void UAooITmtrH6lNj4FET(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((CryptoStream)P_0).FlushFinalBlock();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object U3H0jwT4gj89bvr6Ou(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((MemoryStream)P_0).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void RR7ipejj2kY3eyktOI(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Stream)P_0).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int VO0ucO5SSOQXprGdsC(object P_0, int P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return BitConverter.ToInt32((byte[])P_0, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object FjPJ1iFV8TFEAaj3J9()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return Encoding.Unicode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object Vm791ISGPblEO50qQq(object P_0, object P_1, int P_2, int P_3)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool fctKSXtbGF0a9pJd4k()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool HKj1Sci4802elFgR20()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return false;
	}
}
