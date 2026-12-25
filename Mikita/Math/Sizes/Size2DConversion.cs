using Mikita.Math.Vectors.Planar;
using System.Numerics;

namespace Mikita.Math.Sizes;

/// <summary>
/// Converts two-dimensional sizes to vectors, integer coordinates, and other
/// numeric types.
/// </summary>
public static class Size2DConversion
	{
		extension<T>(Size2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a size whose coordinate readings are the coordinate
				/// readings of <paramref name="size"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Size2D<T> From<TSource>
					(
						Size2D<TSource> size
					)
					where TSource: struct, INumber<TSource>
					=> Size.Of
						(
							T.CreateChecked(size.X),
							T.CreateChecked(size.Y)
						);
			}

		extension<T>(Size2D<T> size)
			where T: struct
			{
				public Vector2D<T> AsVector
					=> new(size.X, size.Y);
			}

		extension<T>(Size2D<T> size)
			where T: struct, IFloatingPoint<T>
			{
				public Size2D<int> ToInt
					=> Size.Of
						(
							T.ConvertToInteger<int>(size.X),
							T.ConvertToInteger<int>(size.Y)
						);
			}
	}