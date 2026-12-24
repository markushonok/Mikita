using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Angles;
using System.Numerics;
using Vector = Mikita.Math.Vectors.Vector;

namespace Mikita.Measurement.Rotations.EulerAngles;

public static class VectorConversion
	{
		public static IVector3D<T> ToRadianVector<T>
			(
				this EulerAngle<T> rotation
			)
			where T: 
				struct,
				INumber<T>,
				IFloatingPointConstants<T>,
				IRootFunctions<T>
			=> Vector.PointingTo
				(
					rotation.X.InRadians,
					rotation.Y.InRadians,
					rotation.Z.InRadians
				);

		public static EulerAngle<T> ToRotationInRadians<T>
			(
				this IVector3D<T> vector
			)
			where T:
				struct,
				INumber<T>,
				IFloatingPointConstants<T>,
				IRootFunctions<T>
			=> Rotation.Of
				(
					Angle.FromRadians(vector.X),
					Angle.FromRadians(vector.Y),
					Angle.FromRadians(vector.Z)
				);
	}