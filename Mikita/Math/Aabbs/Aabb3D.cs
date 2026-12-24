using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public sealed record Aabb3D<T>
	(
		Vector3D<T> Min,
		Vector3D<T> Max
	)
	: IAabb3D<T>
	where T: struct, INumber<T>, IRootFunctions<T>;