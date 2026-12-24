using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities2D;

public static class Velocity2DInstancing
	{
		extension(Velocity2D)
			{
				/// <summary>
				/// Creates a velocity from the speeds along both axes.
				/// </summary>
				public static Velocity2D<T> With<T>
					(
						Speed<T> x,
						Speed<T> y
					)
					where T: struct, INumber<T>
					=> new(x, y);
			}

		extension<T>(Velocity2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// A velocity whose speed is zero along both axes.
				/// </summary>
				public static Velocity2D<T> Zero
					=> new
						(
							X: Speed<T>.Zero,
							Y: Speed<T>.Zero
						);
			}
	}