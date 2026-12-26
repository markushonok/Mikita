using Mikita.Math.Aabbs;
using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Spatial;
using System.Numerics;
using Vector = Mikita.Math.Vectors.Vector;

namespace Mikita.Measurement.Rotations;

/// <summary>
/// Provides vector and bounds transformations through a rotation matrix.
/// </summary>
public static class RotationMatrixMath
	{
		extension<T>(RotationMatrix<T> matrix)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Rotates a vector from local coordinates into the rotated frame.
				/// </summary>
				public Vector3D<T> Rotate(Vector3D<T> vector)
					=> Vector.PointingTo
						(
							x: matrix.XAxis.X * vector.X
								+ matrix.YAxis.X * vector.Y
								+ matrix.ZAxis.X * vector.Z,
							y: matrix.XAxis.Y * vector.X
								+ matrix.YAxis.Y * vector.Y
								+ matrix.ZAxis.Y * vector.Z,
							z: matrix.XAxis.Z * vector.X
								+ matrix.YAxis.Z * vector.Y
								+ matrix.ZAxis.Z * vector.Z
						);

				/// <summary>
				/// Rotates a vector from the rotated frame back into local
				/// coordinates.
				/// </summary>
				public Vector3D<T> InverseRotate(Vector3D<T> vector)
					=> Vector.PointingTo
						(
							x: matrix.XAxis.X * vector.X
								+ matrix.XAxis.Y * vector.Y
								+ matrix.XAxis.Z * vector.Z,
							y: matrix.YAxis.X * vector.X
								+ matrix.YAxis.Y * vector.Y
								+ matrix.YAxis.Z * vector.Z,
							z: matrix.ZAxis.X * vector.X
								+ matrix.ZAxis.Y * vector.Y
								+ matrix.ZAxis.Z * vector.Z
						);

				/// <summary>
				/// Conservative axis-aligned bounds of a box after rotation
				/// around the origin.
				/// </summary>
				public Aabb3D<T> Transform(Aabb3D<T> bounds)
					{
						var half = T.One / T.CreateChecked(2);
						var center = (bounds.Min + bounds.Max) * half;
						var extent = (bounds.Max - bounds.Min) * half;
						var rotated = matrix.Rotate(center);
						var xExtent = T.Abs(matrix.XAxis.X) * extent.X
							+ T.Abs(matrix.YAxis.X) * extent.Y
							+ T.Abs(matrix.ZAxis.X) * extent.Z;
						var yExtent = T.Abs(matrix.XAxis.Y) * extent.X
							+ T.Abs(matrix.YAxis.Y) * extent.Y
							+ T.Abs(matrix.ZAxis.Y) * extent.Z;
						var zExtent = T.Abs(matrix.XAxis.Z) * extent.X
							+ T.Abs(matrix.YAxis.Z) * extent.Y
							+ T.Abs(matrix.ZAxis.Z) * extent.Z;
						var offset = Vector.PointingTo
							(
								xExtent,
								yExtent,
								zExtent
							);
						return Aabb.With
							(
								min: rotated - offset,
								max: rotated + offset
							);
					}
			}
	}