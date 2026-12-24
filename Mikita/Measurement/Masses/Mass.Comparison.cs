using System;
using System.Collections.Generic;
using System.Numerics;

namespace Mikita.Measurement.Masses;

public readonly partial record struct Mass<T>
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Compares this mass with <paramref name="other"/> by their kilogram
		/// readings.
		/// </summary>
		/// <param name="other">The mass to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		public int CompareTo
			(
				Mass<T> other
			)
			=> Comparer<T>.Default.Compare(Kilograms, other.Kilograms);

		/// <summary>
		/// Compares this mass with another value by their kilogram readings. A
		/// <see langword="null"/> value sorts after any mass.
		/// </summary>
		/// <param name="object">The value to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		/// <exception cref="ArgumentException">
		/// <paramref name="object"/> is neither <see langword="null"/> nor a
		/// <see cref="Mass{T}"/>.
		/// </exception>
		public int CompareTo
			(
				object? @object
			)
			=> @object switch
				{
					null => 1,
					Mass<T> other => CompareTo(other),
					_ => throw new ArgumentException
						(
							$"Object must be a {nameof(Mass<>)}.",
							nameof(@object)
						)
				};
	}