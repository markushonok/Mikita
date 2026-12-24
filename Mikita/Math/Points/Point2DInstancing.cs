namespace Mikita.Math.Points;

/// <summary>
/// Creates points from coordinate values.
/// </summary>
public static class Point2DInstancing
	{
		extension(Point2D)
			{
				/// <summary>
				/// Creates a point with the specified coordinates.
				/// </summary>
				public static Point2D<T> With<T>(T x, T y)
					where T: struct
					=> new(x, y);
			}
	}