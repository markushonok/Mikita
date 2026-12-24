using Mikita.Math.Numbers;
using System.Numerics;

namespace Mikita.Math.Vectors.Spatial;

/// <summary>
/// Provides arithmetic operations for three-dimensional vectors.
/// </summary>
public static class Vector3DMath
	{
		extension<T>(Vector3D<T> vector)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public Vector3D<T> LimitLengthTo(T limit)
					=> vector.Normal * T.Min(vector.Length, limit);

				public Vector3D<T> Normal
					=> vector.IsZero
						? vector
						: vector.UnsafeNormal;

				public Vector3D<T> UnsafeNormal
					=> vector / vector.Length;

				public T Length
					=> T.Sqrt
						(
							vector.X * vector.X
								+ vector.Y * vector.Y
								+ vector.Z * vector.Z
						);
			}

		extension<T>(Vector3D<T> vector)
			where T: struct, INumber<T>
			{
				public Vector3D<T> Sign
					=> new
						(
							vector.X.TSign,
							vector.Y.TSign,
							vector.Z.TSign
						);
			}

		extension<T>(Vector3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds two vectors component-wise.
				/// </summary>
				public static Vector3D<T> operator +
					(
						Vector3D<T> augend,
						Vector3D<T> addend
					)
					=> new
						(
							augend.X + addend.X,
							augend.Y + addend.Y,
							augend.Z + addend.Z
						);

				/// <summary>
				/// Subtracts the second vector from the first component-wise.
				/// </summary>
				public static Vector3D<T> operator -
					(
						Vector3D<T> minuend,
						Vector3D<T> subtrahend
					)
					=> new
						(
							minuend.X - subtrahend.X,
							minuend.Y - subtrahend.Y,
							minuend.Z - subtrahend.Z
						);

				/// <summary>
				/// Scales all components by the multiplier.
				/// </summary>
				public static Vector3D<T> operator *
					(
						Vector3D<T> multiplicand,
						T multiplier
					)
					=> new
						(
							multiplicand.X * multiplier,
							multiplicand.Y * multiplier,
							multiplicand.Z * multiplier
						);

				/// <summary>
				/// Multiplies two vectors component-wise.
				/// </summary>
				public static Vector3D<T> operator *
					(
						Vector3D<T> multiplicand,
						Vector3D<T> multiplier
					)
					=> new
						(
							multiplicand.X * multiplier.X,
							multiplicand.Y * multiplier.Y,
							multiplicand.Z * multiplier.Z
						);

				/// <summary>
				/// Divides all components by the divisor.
				/// </summary>
				public static Vector3D<T> operator /
					(
						Vector3D<T> dividend,
						T divisor
					)
					=> new
						(
							dividend.X / divisor,
							dividend.Y / divisor,
							dividend.Z / divisor
						);

				/// <summary>
				/// Divides two vectors component-wise.
				/// </summary>
				public static Vector3D<T> operator /
					(
						Vector3D<T> dividend,
						Vector3D<T> divisor
					)
					=> new
						(
							dividend.X / divisor.X,
							dividend.Y / divisor.Y,
							dividend.Z / divisor.Z
						);
			}
	}