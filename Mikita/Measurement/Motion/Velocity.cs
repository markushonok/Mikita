using Mikita.Measurement.Motion.Speeds;
using Mikita.Measurement.Motion.Velocities2D;
using Mikita.Measurement.Motion.Velocities3D;
using System.Numerics;

namespace Mikita.Measurement.Motion;

public static class Velocity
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

		/// <summary>
		/// Creates a velocity from the speeds along all three axes.
		/// </summary>
		public static Velocity3D<T> With<T>
			(
				Speed<T> x,
				Speed<T> y,
				Speed<T> z
			)
			where T: struct, INumber<T>
			=> new(x, y, z);
	}