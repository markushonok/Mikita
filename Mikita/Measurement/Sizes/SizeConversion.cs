using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Sizes;

/// <summary>
/// Converts measured sizes between numeric types.
/// </summary>
public static class SizeConversion
	{
		extension<T>(Size2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a size whose dimensions are the dimensions of
				/// <paramref name="size"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Size2D<T> From<TSource>
					(
						Size2D<TSource> size
					)
					where TSource: struct, INumber<TSource>
					=> Size.Of
						(
							Length<T>.From(size.Width),
							Length<T>.From(size.Height)
						);
			}

		extension<T>(Size3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a size whose dimensions are the dimensions of
				/// <paramref name="size"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Size3D<T> From<TSource>
					(
						Size3D<TSource> size
					)
					where TSource: struct, INumber<TSource>
					=> Size.Of
						(
							Length<T>.From(size.Width),
							Length<T>.From(size.Height),
							Length<T>.From(size.Depth)
						);
			}
	}