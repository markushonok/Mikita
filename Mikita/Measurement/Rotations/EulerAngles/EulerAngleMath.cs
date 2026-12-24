using System.Numerics;
using Mikita.Measurement.Angles;

namespace Mikita.Measurement.Rotations.EulerAngles;

public static class EulerAngleMath
	{
		extension<T>(EulerAngle<T>)
			where T: struct, INumber<T>, IFloatingPointConstants<T>
			{
				public static EulerAngle<T> operator +
					(
						EulerAngle<T> augend,
						EulerAngle<T> addend
					)
					=> Rotation.Of
						(
							augend.X + addend.X,
							augend.Y + addend.Y,
							augend.Z + addend.Z
						);

				public static EulerAngle<T> operator -
					(
						EulerAngle<T> minuend,
						EulerAngle<T> subtrahend
					)
					=> Rotation.Of
						(
							minuend.X - subtrahend.X,
							minuend.Y - subtrahend.Y,
							minuend.Z - subtrahend.Z
						);

				public static EulerAngle<T> operator *
					(
						EulerAngle<T> multiplicand,
						T multiplier
					)
					=> Rotation.Of
						(
							multiplicand.X * multiplier,
							multiplicand.Y * multiplier,
							multiplicand.Z * multiplier
						);

				public static EulerAngle<T> operator *
					(
						EulerAngle<T> multiplicand,
						EulerAngle<T> multiplier
					)
					=> Rotation.Of
						(
							Angle.FromRadians
								(
									multiplicand.X.InRadians
										* multiplier.X.InRadians
								),
							Angle.FromRadians
								(
									multiplicand.Y.InRadians
										* multiplier.Y.InRadians
								),
							Angle.FromRadians
								(
									multiplicand.Z.InRadians
										* multiplier.Z.InRadians
								)
						);

				public static EulerAngle<T> operator /
					(
						EulerAngle<T> dividend,
						T divisor
					)
					=> Rotation.Of
						(
							dividend.X / divisor,
							dividend.Y / divisor,
							dividend.Z / divisor
						);

				public static EulerAngle<T> operator /
					(
						EulerAngle<T> dividend,
						EulerAngle<T> divisor
					)
					=> Rotation.Of
						(
							Angle.FromRadians
								(
									dividend.X.InRadians
										/ divisor.X.InRadians
								),
							Angle.FromRadians
								(
									dividend.Y.InRadians
										/ divisor.Y.InRadians
								),
							Angle.FromRadians
								(
									dividend.Z.InRadians
										/ divisor.Z.InRadians
								)
						);
			}
	}