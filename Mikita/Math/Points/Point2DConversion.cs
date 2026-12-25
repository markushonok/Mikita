using System.Numerics;

namespace Mikita.Math.Points;

/// <summary>
/// Converts two-dimensional points between numeric types.
/// </summary>
public static class Point2DConversion
	{
		extension<T>(Point2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a point whose coordinates are the coordinate readings
				/// of <paramref name="point"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Point2D<T> From<TSource>
					(
						Point2D<TSource> point
					)
					where TSource: struct, INumber<TSource>
					=> Point2D.With
						(
							T.CreateChecked(point.X),
							T.CreateChecked(point.Y)
						);
			}
	}