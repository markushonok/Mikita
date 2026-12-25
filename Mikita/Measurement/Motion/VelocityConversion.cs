using Mikita.Measurement.Motion.Speeds;
using Mikita.Measurement.Motion.Velocities2D;
using Mikita.Measurement.Motion.Velocities3D;
using System.Numerics;

namespace Mikita.Measurement.Motion;

/// <summary>
/// Converts velocities between numeric types.
/// </summary>
public static class VelocityConversion
	{
		extension<T>(Velocity2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a velocity whose axis speeds are the axis speeds of
				/// <paramref name="velocity"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Velocity2D<T> From<TSource>
					(
						Velocity2D<TSource> velocity
					)
					where TSource: struct, INumber<TSource>
					=> Velocity.With
						(
							Speed<T>.From(velocity.X),
							Speed<T>.From(velocity.Y)
						);
			}

		extension<T>(Velocity3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a velocity whose axis speeds are the axis speeds of
				/// <paramref name="velocity"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Velocity3D<T> From<TSource>
					(
						Velocity3D<TSource> velocity
					)
					where TSource: struct, INumber<TSource>
					=> Velocity.With
						(
							Speed<T>.From(velocity.X),
							Speed<T>.From(velocity.Y),
							Speed<T>.From(velocity.Z)
						);
			}
	}