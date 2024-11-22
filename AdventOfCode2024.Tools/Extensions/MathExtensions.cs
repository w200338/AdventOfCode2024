namespace AdventOfCode2024.Tools.Extensions;

public static class MathExtensions
{
	public static int IntPow(int x, int pow)
	{
		int ret = 1;
		while (pow != 0)
		{
			if ((pow & 1) == 1)
				ret *= x;
			x *= x;
			pow >>= 1;
		}
		return ret;
	}

	public static long LongPow(long x, int pow)
	{
		long ret = 1;
		while (pow != 0)
		{
			if ((pow & 1) == 1)
				ret *= x;
			x *= x;
			pow >>= 1;
		}
		return ret;
	}

	public static int Product<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
	{
		int product = 1;
		checked
		{
			foreach (TSource item in source)
			{
				product *= selector(item);
			}
		}

		return product;
	}


	public static long Product<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
	{
		long product = 1;
		checked
		{
			foreach (TSource item in source)
			{
				product *= selector(item);
			}
		}

		return product;
	}

	public static int Product(this IEnumerable<int> source)
	{
		int product = 1;
		checked
		{
			foreach (int item in source)
			{
				product *= item;
			}
		}

		return product;
	}

	public static long Product(this IEnumerable<long> source)
	{
		long product = 1;
		checked
		{
			foreach (long item in source)
			{
				product *= item;
			}
		}

		return product;
	}
}
