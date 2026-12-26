using Mikita.Math.Vectors.Spatial;

namespace Mikita.Measurement.Rotations;

/// <summary>
/// An orthonormal rotation matrix mapping local coordinates into a rotated
/// frame. Each axis is the image of the corresponding local basis vector.
/// </summary>
public readonly record struct RotationMatrix<T>
	(
		Vector3D<T> XAxis,
		Vector3D<T> YAxis,
		Vector3D<T> ZAxis
	)
	where T: struct;