using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public readonly record struct ValueAabb3D<T>
	(
		Vector3D<T> Min,
		Vector3D<T> Max
	)
	: IAabb3D<T>
	where T: struct, INumber<T>, IRootFunctions<T>
	{
		Vector3D<T> IAabb3D<T>.Min => Min;

		Vector3D<T> IAabb3D<T>.Max => Max;
	}