using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Aabbs;

/// <summary>
/// Converts bounding boxes between numeric types.
/// </summary>
public static class AabbConversion
	{
		extension<T>(Aabb2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a bounding box whose bounds are the bounds of
				/// <paramref name="aabb"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Aabb2D<T> From<TSource>
					(
						Aabb2D<TSource> aabb
					)
					where TSource: struct, INumber<TSource>
					=> Aabb.With
						(
							Vector2D<T>.From(aabb.Min),
							Vector2D<T>.From(aabb.Max)
						);
			}

		extension<T>(Aabb3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a bounding box whose bounds are the bounds of
				/// <paramref name="aabb"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Aabb3D<T> From<TSource>
					(
						Aabb3D<TSource> aabb
					)
					where TSource: struct, INumber<TSource>
					=> Aabb.With
						(
							Vector3D<T>.From(aabb.Min),
							Vector3D<T>.From(aabb.Max)
						);
			}
	}