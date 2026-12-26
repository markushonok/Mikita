using Mikita.Math.Ranges;
using System.Numerics;

namespace Mikita.Measurement.Rotations.Quaternions;

/// <summary>
/// Provides ordering comparisons, range checks, and state checks for
/// quaternions.
/// </summary>
public static class QuaternionComparison
	{
		extension<T>(Range<Quaternion<T>> range)
			where T: struct
			{
				/// <summary>
				/// Determines whether <paramref name="quaternion"/> lies between
				/// the inclusive bounds of <paramref name="range"/> in component
				/// order.
				/// </summary>
				public bool Includes
					(
						Quaternion<T> quaternion
					)
					=> range.Min <= quaternion
						&& quaternion <= range.Max;
			}

		extension<T>(Quaternion<T>)
			where T: struct
			{
				/// <summary>
				/// Determines whether <paramref name="comparandum"/> precedes
				/// <paramref name="comparatum"/> in component order.
				/// </summary>
				public static bool operator <
					(
						Quaternion<T> comparandum,
						Quaternion<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) < 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> precedes or
				/// equals <paramref name="comparatum"/> in component order.
				/// </summary>
				public static bool operator <=
					(
						Quaternion<T> comparandum,
						Quaternion<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) <= 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> follows
				/// <paramref name="comparatum"/> in component order.
				/// </summary>
				public static bool operator >
					(
						Quaternion<T> comparandum,
						Quaternion<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) > 0;

				/// <summary>
				/// Determines whether <paramref name="comparandum"/> follows or
				/// equals <paramref name="comparatum"/> in component order.
				/// </summary>
				public static bool operator >=
					(
						Quaternion<T> comparandum,
						Quaternion<T> comparatum
					)
					=> comparandum.CompareTo(comparatum) >= 0;
			}

		extension<T>(Quaternion<T> quaternion)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether all four components are equal to zero.
				/// </summary>
				public bool IsZero
					=> quaternion == Quaternion<T>.Zero;

				/// <summary>
				/// Determines whether at least one component is not zero.
				/// </summary>
				public bool IsNotZero
					=> quaternion != Quaternion<T>.Zero;

				/// <summary>
				/// Determines whether the first non-zero component in W, X, Y, Z
				/// order is positive.
				/// </summary>
				public bool IsCanonical
					=> quaternion.W != T.Zero
						? quaternion.W > T.Zero
						: quaternion.X != T.Zero
							? quaternion.X > T.Zero
							: quaternion.Y != T.Zero
								? quaternion.Y > T.Zero
								: quaternion.Z > T.Zero;

				/// <summary>
				/// Determines whether all components are finite and the squared
				/// norm is within <paramref name="tolerance"/> of one.
				/// </summary>
				public bool IsUnit(T tolerance)
					=> T.IsFinite(quaternion.NormSquared)
						&& T.Abs(quaternion.NormSquared - T.One) <= tolerance;
			}
	}