using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Sizes;

/// <summary>
/// Provides arithmetic operations for three-dimensional sizes.
/// </summary>
public static class Size3DMath
	{
		extension<T>(Size3D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds two sizes component-wise.
				/// </summary>
				public static Size3D<T> operator +
					(
						Size3D<T> augend,
						Size3D<T> addend
					)
					=> new
						(
							augend.Width + addend.Width,
							augend.Height + addend.Height,
							augend.Depth + addend.Depth
						);

				/// <summary>
				/// Subtracts the second size from the first component-wise.
				/// </summary>
				public static Size3D<T> operator -
					(
						Size3D<T> minuend,
						Size3D<T> subtrahend
					)
					=> new
						(
							minuend.Width - subtrahend.Width,
							minuend.Height - subtrahend.Height,
							minuend.Depth - subtrahend.Depth
						);

				/// <summary>
				/// Scales every dimension of a size by the multiplier.
				/// </summary>
				public static Size3D<T> operator *
					(
						Size3D<T> multiplicand,
						T multiplier
					)
					=> new
						(
							multiplicand.Width * multiplier,
							multiplicand.Height * multiplier,
							multiplicand.Depth * multiplier
						);

				/// <summary>
				/// Divides every dimension of a size by the divisor.
				/// </summary>
				public static Size3D<T> operator /
					(
						Size3D<T> dividend,
						T divisor
					)
					=> new
						(
							dividend.Width / divisor,
							dividend.Height / divisor,
							dividend.Depth / divisor
						);
			}
	}