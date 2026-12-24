using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Sizes;
using System.Numerics;

namespace Mikita.Math.Aabbs;

public static class AabbInstancing
	{
		extension(Aabb)
			{
				public static Aabb2D<T> With<T>
					(
						ValueVector2D<T> min,
						ValueVector2D<T> max
					)
					where T: struct, INumber<T>
					=> new(min, max);

				public static Aabb3D<T> With<T>(Size3D<T> size)
					where T: struct, INumber<T>, IRootFunctions<T>
					=> Aabb.WithSize(Vectors.Vector.WithAxes(size));

				public static Aabb3D<T> With<T>
					(
						IVector3D<T> min,
						IVector3D<T> max
					)
					where T: INumber<T>, IRootFunctions<T>
					=> new(min, max);

				public static ValueAabb3D<T> With<T>
					(
						ValueVector3D<T> min,
						ValueVector3D<T> max
					)
					where T: struct, INumber<T>, IRootFunctions<T>
					=> new(min, max);

				public static Aabb3D<T> WithSize<T>(IVector3D<T> size)
					where T: INumber<T>, IRootFunctions<T>
					=> new
						(
							Min: size * -T.CreateChecked(0.5),
							Max: size * T.CreateChecked(0.5)
						);
			}
	}