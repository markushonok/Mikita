using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Positions;

/// <summary>
/// Converts positions between numeric types.
/// </summary>
public static class PositionConversion
	{
		extension<T>(Position2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a position whose coordinates are the coordinates of
				/// <paramref name="position"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Position2D<T> From<TSource>
					(
						Position2D<TSource> position
					)
					where TSource: struct, INumber<TSource>
					=> Position.At
						(
							Length<T>.From(position.X),
							Length<T>.From(position.Y)
						);
			}

		extension<T>(Position3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a position whose coordinates are the coordinates of
				/// <paramref name="position"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Position3D<T> From<TSource>
					(
						Position3D<TSource> position
					)
					where TSource: struct, INumber<TSource>
					=> Position.At
						(
							Length<T>.From(position.X),
							Length<T>.From(position.Y),
							Length<T>.From(position.Z)
						);
			}
	}