using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Rotations.Quaternions;
using System.Numerics;
using Vector = Mikita.Math.Vectors.Vector;

namespace Mikita.Measurement.Rotations;

/// <summary>
/// Converts rotation matrices from quaternions and between numeric types.
/// </summary>
public static class RotationMatrixConversion
	{
		extension<T>(RotationMatrix<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a matrix whose axis vectors are the axis vectors of
				/// <paramref name="matrix"/> converted to <typeparamref name="T"/>.
				/// </summary>
				public static RotationMatrix<T> From<TSource>
					(
						RotationMatrix<TSource> matrix
					)
					where TSource: struct, INumber<TSource>
					=> new
						(
							Vector3D<T>.From(matrix.XAxis),
							Vector3D<T>.From(matrix.YAxis),
							Vector3D<T>.From(matrix.ZAxis)
						);
			}

		extension<T>(RotationMatrix<T>)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				/// <summary>
				/// Creates an orthonormal matrix representing the orientation
				/// of a non-zero quaternion. The quaternion is normalized before
				/// conversion.
				/// </summary>
				public static RotationMatrix<T> From
					(
						Quaternion<T> quaternion
					)
					{
						var (w, x, y, z) = quaternion.Normalized;
						var xx = x * x;
						var yy = y * y;
						var zz = z * z;
						var xy = x * y;
						var xz = x * z;
						var yz = y * z;
						var wx = w * x;
						var wy = w * y;
						var wz = w * z;
						var two = T.CreateChecked(2);
						return new
							(
								Vector.PointingTo
									(
										x: T.One - two * (yy + zz),
										y: two * (xy + wz),
										z: two * (xz - wy)
									),
								Vector.PointingTo
									(
										x: two * (xy - wz),
										y: T.One - two * (xx + zz),
										z: two * (yz + wx)
									),
								Vector.PointingTo
									(
										x: two * (xz + wy),
										y: two * (yz - wx),
										z: T.One - two * (xx + yy)
									)
							);
					}
			}
	}