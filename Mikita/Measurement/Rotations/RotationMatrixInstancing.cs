using Mikita.Math.Vectors;
using System.Numerics;
using Vector = Mikita.Math.Vectors.Vector;

namespace Mikita.Measurement.Rotations;

/// <summary>
/// Creates rotation matrices with no rotation.
/// </summary>
public static class RotationMatrixInstancing
	{
		extension<T>(RotationMatrix<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// The identity rotation matrix.
				/// </summary>
				public static RotationMatrix<T> Identity
					=> new
						(
							Vector.PointingTo
								(
									x: T.One,
									y: T.Zero,
									z: T.Zero
								),
							Vector.PointingTo
								(
									x: T.Zero,
									y: T.One,
									z: T.Zero
								),
							Vector.PointingTo
								(
									x: T.Zero,
									y: T.Zero,
									z: T.One
								)
						);
			}
	}