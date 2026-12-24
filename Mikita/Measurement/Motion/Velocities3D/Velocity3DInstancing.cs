using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

public static class Velocity3DInstancing
	{
		extension<T>(Velocity3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// A velocity whose speed is zero along all three axes.
				/// </summary>
				public static Velocity3D<T> Zero
					=> new
						(
							X: Speed<T>.Zero,
							Y: Speed<T>.Zero,
							Z: Speed<T>.Zero
						);
			}
	}