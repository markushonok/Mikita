using System;
using System.Collections.Generic;
using System.Numerics;

namespace Mikita.Measurement.Temperatures;

public readonly partial record struct Temperature<T>
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Compares this temperature with <paramref name="other"/> by their
		/// Kelvin readings.
		/// </summary>
		/// <param name="other">The temperature to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		public int CompareTo
			(
				Temperature<T> other
			)
			=> Comparer<T>.Default.Compare(Kelvin, other.Kelvin);

		/// <summary>
		/// Compares this temperature with another value by their Kelvin
		/// readings. A <see langword="null"/> value sorts after any
		/// temperature.
		/// </summary>
		/// <param name="object">The value to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		/// <exception cref="ArgumentException">
		/// <paramref name="object"/> is neither <see langword="null"/> nor a
		/// <see cref="Temperature{T}"/>.
		/// </exception>
		public int CompareTo
			(
				object? @object
			)
			=> @object switch
				{
					null => 1,
					Temperature<T> other => CompareTo(other),
					_ => throw new ArgumentException
						(
							$"Object must be a {nameof(Temperature<>)}.",
							nameof(@object)
						)
				};
	}