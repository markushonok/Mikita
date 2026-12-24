using System;
using System.Collections.Generic;
using System.Numerics;

namespace Mikita.Measurement.Motion.Accelerations;

public readonly partial record struct Acceleration<T>
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Compares this acceleration with <paramref name="other"/> by their
		/// meter-per-second-squared readings.
		/// </summary>
		/// <param name="other">The acceleration to compare with.</param>
		public int CompareTo
			(
				Acceleration<T> other
			)
			=> Comparer<T>.Default.Compare
				(
					MetersPerSecondSquared,
					other.MetersPerSecondSquared
				);

		/// <summary>
		/// Compares this acceleration with another value by their readings. A
		/// <see langword="null"/> value sorts after any acceleration.
		/// </summary>
		/// <param name="object">The value to compare with.</param>
		/// <exception cref="ArgumentException">
		/// <paramref name="object"/> is neither <see langword="null"/> nor an
		/// <see cref="Acceleration{T}"/>.
		/// </exception>
		public int CompareTo
			(
				object? @object
			)
			=> @object switch
				{
					null => 1,
					Acceleration<T> other => CompareTo(other),
					_ => throw new ArgumentException
						(
							$"Object must be a {nameof(Acceleration<>)}.",
							nameof(@object)
						)
				};
	}