using Mikita.Math.Sizes;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Mikita.Math.Vectors.Planar;

/// <summary>
/// Provides arithmetic operations for two-dimensional vectors.
/// </summary>
public static class Vector2DMath
	{
		extension(Vector)
			{
				public static Vector2D<T> InMiddleBetween<T>
					(
						IReadOnlyCollection<Vector2D<T>> vectors
					)
					where T: struct, INumber<T>
					=> vectors.Aggregate((left, right) => left + right)
						/ T.CreateChecked(vectors.Count);

				public static Vector2D<T> InMiddleBetween<T>
					(
						Vector2D<T> a,
						Vector2D<T> b
					)
					where T: struct, INumber<T>
					=> (a + b) / T.CreateChecked(2);
			}

		extension<T>(Vector2D<T> vector)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public Vector2D<T> LimitLengthTo(T limit)
					=> vector.Normal * T.Min(vector.Length, limit);
			}

		extension<T>(Vector2D<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Adds two vectors component-wise.
				/// </summary>
				public static Vector2D<T> operator +
					(
						Vector2D<T> augend,
						Vector2D<T> addend
					)
					=> new
						(
							augend.X + addend.X,
							augend.Y + addend.Y
						);

				/// <summary>
				/// Subtracts the second vector from the first component-wise.
				/// </summary>
				public static Vector2D<T> operator -
					(
						Vector2D<T> minuend,
						Vector2D<T> subtrahend
					)
					=> new
						(
							minuend.X - subtrahend.X,
							minuend.Y - subtrahend.Y
						);

				/// <summary>
				/// Scales both components by the multiplier.
				/// </summary>
				public static Vector2D<T> operator *
					(
						Vector2D<T> multiplicand,
						T multiplier
					)
					=> new
						(
							multiplicand.X * multiplier,
							multiplicand.Y * multiplier
						);

				/// <summary>
				/// Multiplies two vectors component-wise.
				/// </summary>
				public static Vector2D<T> operator *
					(
						Vector2D<T> multiplicand,
						Vector2D<T> multiplier
					)
					=> new
						(
							multiplicand.X * multiplier.X,
							multiplicand.Y * multiplier.Y
						);

				/// <summary>
				/// Divides both components by the divisor.
				/// </summary>
				public static Vector2D<T> operator /
					(
						Vector2D<T> dividend,
						T divisor
					)
					=> new
						(
							dividend.X / divisor,
							dividend.Y / divisor
						);

				/// <summary>
				/// Divides both components by the coordinates of a size.
				/// </summary>
				public static Vector2D<T> operator /
					(
						Vector2D<T> dividend,
						Size2D<T> divisor
					)
					=> dividend / divisor.AsVector;

				/// <summary>
				/// Divides two vectors component-wise.
				/// </summary>
				public static Vector2D<T> operator /
					(
						Vector2D<T> dividend,
						Vector2D<T> divisor
					)
					=> new
						(
							dividend.X / divisor.X,
							dividend.Y / divisor.Y
						);
			}
	}