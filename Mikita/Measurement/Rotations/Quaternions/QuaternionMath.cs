using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Spatial;
using System.Numerics;
using Vector = Mikita.Math.Vectors.Vector;

namespace Mikita.Measurement.Rotations.Quaternions;

/// <summary>
/// Provides arithmetic operations over quaternion components.
/// </summary>
public static class QuaternionMath
	{
		extension<T>(Quaternion<T> quaternion)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Returns the conjugate with negated X, Y, and Z components.
				/// </summary>
				public Quaternion<T> Conjugate
					=> new
						(
							quaternion.W,
							-quaternion.X,
							-quaternion.Y,
							-quaternion.Z
						);

				/// <summary>
				/// Returns the sum of the squared component values.
				/// </summary>
				public T NormSquared
					=> quaternion.W * quaternion.W
						+ quaternion.X * quaternion.X
						+ quaternion.Y * quaternion.Y
						+ quaternion.Z * quaternion.Z;

				/// <summary>
				/// Returns the multiplicative inverse: the conjugate divided by
				/// the squared norm. Division by zero occurs for the zero
				/// quaternion.
				/// </summary>
				public Quaternion<T> Inverse
					=> quaternion.Conjugate / quaternion.NormSquared;

				/// <summary>
				/// Returns the equivalent orientation whose first non-zero
				/// component in W, X, Y, Z order is positive.
				/// </summary>
				public Quaternion<T> Canonical
					=> quaternion.IsCanonical ? quaternion : -quaternion;

				/// <summary>
				/// Rotates <paramref name="vector"/> from local coordinates
				/// into the rotated frame by a unit quaternion.
				/// </summary>
				public Vector3D<T> Rotate
					(
						Vector3D<T> vector
					)
					{
						var two = T.CreateChecked(2);
						var tx = two * (quaternion.Y * vector.Z
							- quaternion.Z * vector.Y);
						var ty = two * (quaternion.Z * vector.X
							- quaternion.X * vector.Z);
						var tz = two * (quaternion.X * vector.Y
							- quaternion.Y * vector.X);
						return Vector.PointingTo
							(
								x: vector.X + quaternion.W * tx
									+ quaternion.Y * tz
									- quaternion.Z * ty,
								y: vector.Y + quaternion.W * ty
									+ quaternion.Z * tx
									- quaternion.X * tz,
								z: vector.Z + quaternion.W * tz
									+ quaternion.X * ty
									- quaternion.Y * tx
							);
					}
			}

		extension<T>(Quaternion<T> quaternion)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				/// <summary>
				/// Returns the Euclidean norm of the quaternion.
				/// </summary>
				public T Norm
					=> T.Sqrt(quaternion.NormSquared);

				/// <summary>
				/// Returns the quaternion scaled to unit norm. Division by zero
				/// occurs for the zero quaternion.
				/// </summary>
				public Quaternion<T> Normalized
					=> quaternion / quaternion.Norm;
			}

		extension<T>(Quaternion<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds corresponding components of two quaternions.
				/// </summary>
				public static Quaternion<T> operator +
					(
						Quaternion<T> augend,
						Quaternion<T> addend
					)
					=> new
						(
							augend.W + addend.W,
							augend.X + addend.X,
							augend.Y + addend.Y,
							augend.Z + addend.Z
						);

				/// <summary>
				/// Subtracts corresponding components of two quaternions.
				/// </summary>
				public static Quaternion<T> operator -
					(
						Quaternion<T> minuend,
						Quaternion<T> subtrahend
					)
					=> new
						(
							minuend.W - subtrahend.W,
							minuend.X - subtrahend.X,
							minuend.Y - subtrahend.Y,
							minuend.Z - subtrahend.Z
						);

				/// <summary>
				/// Negates all components of the quaternion.
				/// </summary>
				public static Quaternion<T> operator -
					(
						Quaternion<T> value
					)
					=> new
						(
							-value.W,
							-value.X,
							-value.Y,
							-value.Z
						);

				/// <summary>
				/// Scales every component by a scalar multiplier.
				/// </summary>
				public static Quaternion<T> operator *
					(
						Quaternion<T> multiplicand,
						T multiplier
					)
					=> new
						(
							multiplicand.W * multiplier,
							multiplicand.X * multiplier,
							multiplicand.Y * multiplier,
							multiplicand.Z * multiplier
						);

				/// <summary>
				/// Multiplies two quaternions using the Hamilton product.
				/// </summary>
				public static Quaternion<T> operator *
					(
						Quaternion<T> left,
						Quaternion<T> right
					)
					=> new
						(
							left.W * right.W
								- left.X * right.X
								- left.Y * right.Y
								- left.Z * right.Z,
							left.W * right.X
								+ left.X * right.W
								+ left.Y * right.Z
								- left.Z * right.Y,
							left.W * right.Y
								- left.X * right.Z
								+ left.Y * right.W
								+ left.Z * right.X,
							left.W * right.Z
								+ left.X * right.Y
								- left.Y * right.X
								+ left.Z * right.W
						);

				/// <summary>
				/// Divides every component by a scalar divisor.
				/// </summary>
				public static Quaternion<T> operator /
					(
						Quaternion<T> dividend,
						T divisor
					)
					=> new
						(
							dividend.W / divisor,
							dividend.X / divisor,
							dividend.Y / divisor,
							dividend.Z / divisor
						);
			}
	}