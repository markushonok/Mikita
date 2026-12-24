using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Sizes;

public static class SizeInstancing
	{
		extension(Size)
			{
				public static Size2D<T> Of<T>
					(
						Length<T> width,
						Length<T> height
					)
					where T: struct, INumber<T>
					=> new(width, height);

				public static Size3D<T> Of<T>
					(
						Length<T> width,
						Length<T> height,
						Length<T> depth
					)
					where T: struct, INumber<T>
					=> new(width, height, depth);

				public static Size2D<T> Square<T>(Length<T> side)
					where T: struct, INumber<T>
					=> new
						(
							Width: side,
							Height: side
						);

				public static Size3D<T> Cube<T>(Length<T> side)
					where T: struct, INumber<T>
					=> new
						(
							Width: side,
							Height: side,
							Depth: side
						);
			}

		extension<T>(Size2D<T>)
			where T: struct, INumber<T>
			{
				public static Size2D<T> Zero
					=> new
						(
							Width: Length<T>.Zero,
							Height: Length<T>.Zero
						);
			}
	}