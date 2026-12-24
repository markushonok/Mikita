using System;
using System.Collections.Generic;
using System.Numerics;

namespace Mikita.Measurement.Lengths;

public readonly partial record struct Length<T>
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Compares this length with <paramref name="other"/> by their meter
		/// readings.
		/// </summary>
		/// <param name="other">The length to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		public int CompareTo
			(
				Length<T> other
			)
			=> Comparer<T>.Default.Compare(Meters, other.Meters);

		/// <summary>
		/// Compares this length with another value by their meter readings. A
		/// <see langword="null"/> value sorts after any length.
		/// </summary>
		/// <param name="object">The value to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		/// <exception cref="ArgumentException">
		/// <paramref name="object"/> is neither <see langword="null"/> nor a
		/// <see cref="Length{T}"/>.
		/// </exception>
		public int CompareTo
			(
				object? @object
			)
			=> @object switch
				{
					null => 1,
					Length<T> other => CompareTo(other),
					_ => throw new ArgumentException
						(
							$"Object must be a {nameof(Length<>)}.",
							nameof(@object)
						)
				};
	}