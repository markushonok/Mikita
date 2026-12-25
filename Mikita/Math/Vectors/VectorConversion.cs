using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;
using System.Numerics;

namespace Mikita.Math.Vectors;

/// <summary>
/// Converts vectors between numeric types.
/// </summary>
public static class VectorConversion
	{
		extension<T>(Vector2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a vector whose components are the component readings
				/// of <paramref name="vector"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Vector2D<T> From<TSource>
					(
						Vector2D<TSource> vector
					)
					where TSource: struct, INumber<TSource>
					=> Vector.PointingTo
						(
							T.CreateChecked(vector.X),
							T.CreateChecked(vector.Y)
						);
			}

		extension<T>(Vector3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a vector whose components are the component readings
				/// of <paramref name="vector"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Vector3D<T> From<TSource>
					(
						Vector3D<TSource> vector
					)
					where TSource: struct, INumber<TSource>
					=> Vector.PointingTo
						(
							T.CreateChecked(vector.X),
							T.CreateChecked(vector.Y),
							T.CreateChecked(vector.Z)
						);
			}
	}