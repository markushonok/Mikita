using Mikita.Math.Points;
using Mikita.Math.Vectors.Planar;
using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Positions;
using Mikita.Measurement.Sizes;
using System.Numerics;

namespace Mikita.Math.Vectors;

public static class VectorInstancing
	{
		extension(Vector)
			{
				public static Vector3D<T> PointingTo<T>
					(
						Position3D<T> position
					)
					where T: struct, INumber<T>, IRootFunctions<T>
					=> Vector.PointingTo
						(
							position.X.Meters,
							position.Y.Meters,
							position.Z.Meters
						);

				public static Vector2D<T> PointingTo<T>(T x, T y)
					where T: struct
					=> new(x, y);

				public static Vector3D<T> PointingTo<T>(T x, T y, T z)
					where T: struct
					=> new(x, y, z);

				public static Vector3D<T> WithAxes<T>
					(
						Size3D<T> size
					)
					where T: struct, INumber<T>, IRootFunctions<T>
					=> Vector.PointingTo
						(
							x: size.Width.Meters,
							y: size.Height.Meters,
							z: size.Depth.Meters
						);

				public static Vector2D<T> To<T>
					(
						IPoint2D<T> point
					)
					where T: struct
					=> new(point.X, point.Y);
			}
	}