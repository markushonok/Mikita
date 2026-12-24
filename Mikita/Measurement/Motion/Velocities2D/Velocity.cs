using Mikita.Measurement.Motion.Speeds;
using Mikita.Measurement.Motion.Velocities3D;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities2D;

public static partial class Velocity
	{
		public static Velocity3D<T> Of<T>
			(
				Speed<T> x,
				Speed<T> y,
				Speed<T> z
			)
			where T: struct, INumber<T>
			=> new(x, y, z);
	}