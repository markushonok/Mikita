using Mikita.Math.Vectors.Spatial;
using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Positions;

public static class PositionInstancing
	{
		extension(Position)
			{
				public static Position2D<T> At<T>
					(
						Length<T> x,
						Length<T> y
					)
					where T: struct, INumber<T>
					=> new(x, y);

				public static Position3D<T> At<T>
					(
						Length<T> x,
						Length<T> y,
						Length<T> z
					)
					where T: struct, INumber<T>
					=> new(x, y, z);

				public static Position3D<T> InMetersPointedBy<T>
					(
						IVector3D<T> vector
					)
					where T: struct, INumber<T>, IRootFunctions<T>
					=> new
						(
							Length.FromMeters(vector.X),
							Length.FromMeters(vector.Y),
							Length.FromMeters(vector.Z)
						);
			}

		extension<T>(Position3D<T>)
			where T: struct, INumber<T>
			{
				public static Position3D<T> Zero
					=> new
						(
							X: Length<T>.Zero,
							Y: Length<T>.Zero,
							Z: Length<T>.Zero
						);
			}
	}