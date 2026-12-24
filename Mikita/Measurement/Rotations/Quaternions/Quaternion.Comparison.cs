using System;
using System.Collections.Generic;

namespace Mikita.Measurement.Rotations.Quaternions;

public readonly partial record struct Quaternion<T>
	where T: struct
	{
		/// <summary>
		/// Compares this quaternion with <paramref name="other"/> in
		/// lexicographic component order: W, then X, then Y, then Z.
		/// </summary>
		/// <param name="other">The quaternion to compare with.</param>
		/// <returns>
		/// A negative value when this quaternion precedes
		/// <paramref name="other"/>, zero when all components are equal, and a
		/// positive value when it follows <paramref name="other"/>.
		/// </returns>
		public int CompareTo
			(
				Quaternion<T> other
			)
			{
				var comparison = Compare(W, other.W);
				if (comparison is not 0) return comparison;

				comparison = Compare(X, other.X);
				if (comparison is not 0) return comparison;

				comparison = Compare(Y, other.Y);
				return comparison is not 0
					? comparison
					: Compare(Z, other.Z);
			}

		/// <summary>
		/// Compares this quaternion with another value. A <see langword="null"/>
		/// value sorts after any quaternion.
		/// </summary>
		/// <param name="object">The value to compare with.</param>
		/// <returns>
		/// A negative value when this quaternion precedes <paramref name="object"/>
		/// in component order, zero when they are equal, and a positive value
		/// when it follows <paramref name="object"/>.
		/// </returns>
		/// <exception cref="ArgumentException">
		/// <paramref name="object"/> is neither <see langword="null"/> nor a
		/// <see cref="Quaternion{T}"/>.
		/// </exception>
		public int CompareTo
			(
				object? @object
			)
			=> @object switch
				{
					null => 1,
					Quaternion<T> other => CompareTo(other),
					_ => throw new ArgumentException
						(
							$"Object must be a {nameof(Quaternion<>)}.",
							nameof(@object)
						)
				};

		private static int Compare
			(
				T left,
				T right
			)
			=> Comparer<T>.Default.Compare(left, right);
	}