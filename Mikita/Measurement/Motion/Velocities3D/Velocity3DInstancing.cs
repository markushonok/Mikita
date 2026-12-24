using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

public static class Velocity3DInstancing
	{
		extension<T>(Velocity3D<T>)
			where T: struct, INumber<T>
			{
				public static Velocity3D<T> Zero
					=> new
						(
							x: Speed<T>.Zero,
							y: Speed<T>.Zero,
							z: Speed<T>.Zero
						);
			}
	}