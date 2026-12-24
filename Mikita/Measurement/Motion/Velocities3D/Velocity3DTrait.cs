using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

/// <summary>
/// Provides magnitude calculations for three-dimensional velocities.
/// </summary>
public static class Velocity3DTrait
	{
		extension<T>(Velocity3D<T> velocity)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				/// <summary>
				/// Returns the magnitude of the velocity.
				/// </summary>
				public Speed<T> Speed
					=> Speed.FromMetersPerSecond
						(
							T.Sqrt
								(
									velocity.X.MetersPerSecond
										* velocity.X.MetersPerSecond
										+ velocity.Y.MetersPerSecond
											* velocity.Y.MetersPerSecond
										+ velocity.Z.MetersPerSecond
											* velocity.Z.MetersPerSecond
								)
						);
			}
	}