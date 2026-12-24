using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public interface IAabb3D<T>
	where T: struct, INumber<T>, IRootFunctions<T>
	{
		Vector3D<T> Min { get; }

		Vector3D<T> Max { get; }
	}