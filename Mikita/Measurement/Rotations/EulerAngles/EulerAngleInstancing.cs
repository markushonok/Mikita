using Mikita.Measurement.Angles;
using System.Numerics;

namespace Mikita.Measurement.Rotations.EulerAngles;

public static class EulerAngleInstancing
	{
		extension<T>(EulerAngle<T>)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				public static EulerAngle<T> Zero
					=> new
						(
							X: Angle<T>.Zero,
							Y: Angle<T>.Zero,
							Z: Angle<T>.Zero
						);
			}
	}