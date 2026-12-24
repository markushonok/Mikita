using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Vectors;

public static class VectorDeconstruction
	{
		public static void Deconstruct<T>
			(
				this Vector3D<T> vector,
				out T x,
				out T y,
				out T z
			)
			where T: struct, INumber<T>
			{
				x = vector.X;
				y = vector.Y;
				z = vector.Z;
			}
	}