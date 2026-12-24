using Mikita.Measurement.Lengths;
using Mikita.Measurement.Sizes;
using System.Numerics;

namespace Mikita.Measurement.Positions;

/// <summary>
/// Provides arithmetic operations for three-dimensional positions.
/// </summary>
public static class PositionMath
	{
		extension<T>(Position3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds two positions component-wise.
				/// </summary>
				public static Position3D<T> operator +
					(
						Position3D<T> augend,
						Position3D<T> addend
					)
					=> new
						(
							augend.X + addend.X,
							augend.Y + addend.Y,
							augend.Z + addend.Z
						);

				/// <summary>
				/// Adds the width, height, and depth of a size to a position.
				/// </summary>
				public static Position3D<T> operator +
					(
						Position3D<T> augend,
						Size3D<T> addend
					)
					=> new
						(
							augend.X + addend.Width,
							augend.Y + addend.Height,
							augend.Z + addend.Depth
						);

				/// <summary>
				/// Subtracts the width, height, and depth of a size from a
				/// position.
				/// </summary>
				public static Position3D<T> operator -
					(
						Position3D<T> minuend,
						Size3D<T> subtrahend
					)
					=> new
						(
							minuend.X - subtrahend.Width,
							minuend.Y - subtrahend.Height,
							minuend.Z - subtrahend.Depth
						);
			}
	}