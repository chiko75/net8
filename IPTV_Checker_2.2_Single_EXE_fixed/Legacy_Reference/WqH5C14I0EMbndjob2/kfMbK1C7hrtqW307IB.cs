using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using h7TGI2V2DxS0jVUq1r;
using v0o9IVmskD3byIlrtX;

namespace WqH5C14I0EMbndjob2;

internal class kfMbK1C7hrtqW307IB
{
	private static Hashtable gV4JQY5AFx;

	private static Hashtable GIIJ90GC0T;

	private static bool kZkJpK6F29;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void lLHifFIsCLsZtjvFfN0i()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		if (!kZkJpK6F29)
		{
			kZkJpK6F29 = true;
			AppDomain appDomain = (AppDomain)pDrng9GQYfHl7Nw75EI();
			appDomain.AssemblyResolve += DEUJqNMQGc;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Assembly DEUJqNMQGc(object P_0, ResolveEventArgs P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		lock (gV4JQY5AFx)
		{
			string text = P_1.Name.Trim();
			object obj = gV4JQY5AFx[text];
			if (obj == null)
			{
				try
				{
					string text2 = gtGJ7Fsv2f(text);
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					Assembly[] array = assemblies;
					foreach (Assembly assembly in array)
					{
						if ((string)CEkvK8GOIIrBJ8cRruO(((AssemblyName)o5vpfAGsR7Wv9bqSsFC(assembly)).Name) == text2.ToUpper())
						{
							return assembly;
						}
					}
				}
				catch
				{
				}
			}
			if (obj == null)
			{
				try
				{
					RSACryptoServiceProvider.UseMachineKeyStore = true;
					string text3 = gtGJ7Fsv2f(text);
					byte[] bytes = Encoding.Unicode.GetBytes(text3);
					string text4 = odxtI4JlJJrScg7Mtm.AkUehurNQF(4182) + Convert.ToBase64String((byte[])hqBAvhGmmWuH2JXxOyP(bytes));
					Stream manifestResourceStream = Type.GetTypeFromHandle(Sn85XRG3xaDQ1Kg8E5v(33554471)).Assembly.GetManifestResourceStream(text4);
					if (manifestResourceStream != null)
					{
						try
						{
							BinaryReader binaryReader = new BinaryReader(manifestResourceStream);
							JQcXVgGNRcrel1BEcMP(binaryReader.BaseStream, 0L);
							byte[] array2 = new byte[manifestResourceStream.Length];
							binaryReader.Read(array2, 0, array2.Length);
							binaryReader.Close();
							bool flag = false;
							Assembly assembly2 = null;
							try
							{
								assembly2 = Assembly.Load(array2);
							}
							catch (FileLoadException)
							{
								flag = true;
							}
							catch (BadImageFormatException)
							{
								flag = true;
							}
							if (flag)
							{
								string path = Path.Combine(Path.GetTempPath(), text4);
								string text5 = Path.Combine(path, (string)OrMWiDGChyolJRo6319(text3, odxtI4JlJJrScg7Mtm.AkUehurNQF(4214)));
								if (!File.Exists(text5) || !GIIJ90GC0T.ContainsKey(text5))
								{
									try
									{
										GIIJ90GC0T[text5] = null;
										if (!Directory.Exists(Path.GetDirectoryName(text5)))
										{
											Directory.CreateDirectory(Path.GetDirectoryName(text5));
										}
										FileStream fileStream = new FileStream(text5, FileMode.Create, FileAccess.Write);
										fileStream.Write(array2, 0, array2.Length);
										fileStream.Close();
									}
									catch
									{
									}
								}
								assembly2 = Assembly.LoadFile(text5);
								gV4JQY5AFx.Add(text, assembly2);
							}
							else
							{
								gV4JQY5AFx.Add(text, assembly2);
							}
							return assembly2;
						}
						catch (Exception)
						{
						}
					}
				}
				catch (Exception)
				{
				}
				return null;
			}
			return (Assembly)obj;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string gtGJ7Fsv2f(string P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		string text = P_0.Trim();
		int num = text.IndexOf(',');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		return text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public kfMbK1C7hrtqW307IB()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static kfMbK1C7hrtqW307IB()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		gV4JQY5AFx = new Hashtable();
		GIIJ90GC0T = new Hashtable();
		kZkJpK6F29 = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object pDrng9GQYfHl7Nw75EI()
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return AppDomain.CurrentDomain;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object o5vpfAGsR7Wv9bqSsFC(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((Assembly)P_0).GetName();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object CEkvK8GOIIrBJ8cRruO(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return ((string)P_0).ToUpper();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object hqBAvhGmmWuH2JXxOyP(object P_0)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return odxtI4JlJJrScg7Mtm.YOXe5A9wqV((byte[])P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static RuntimeTypeHandle Sn85XRG3xaDQ1Kg8E5v(int token)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return O9Kkf1IGdjfOR7Bcfn.P59AtU4hk32Xi(token);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void JQcXVgGNRcrel1BEcMP(object P_0, long P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		((Stream)P_0).Position = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static object OrMWiDGChyolJRo6319(object P_0, object P_1)
	{
		while (false)
		{
			_ = ((object[])null)[0];
		}
		return (string)P_0 + (string)P_1;
	}
}
