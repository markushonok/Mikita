using System;
using System.Collections.Generic;
using System.Numerics;

namespace Mikita.Measurement.Angles;

public readonly partial record struct Angle<T>
	where T: struct, INumber<T>, IFloatingPointConstants<T>
	{
		/// <summary>
		/// Compares this angle with <paramref name="other"/> by their radian
		/// readings.
		/// </summary>
		/// <param name="other">The angle to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		public int CompareTo
			(
				Angle<T> other
			)
			=> Comparer<T>.Default.Compare(InRadians, other.InRadians);

		/// <summary>
		/// Compares this angle with another value by their radian readings. A
		/// <see langword="null"/> value sorts after any angle.
		/// </summary>
		/// <param name="object">The value to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		/// <exception cref="ArgumentException">
		/// <paramref name="object"/> is neither <see langword="null"/> nor an
		/// <see cref="Angle{T}"/>.
		/// </exception>
		public int CompareTo
			(
				object? @object
			)
			=> @object switch
				{
					null => 1,
					Angle<T> other => CompareTo(other),
					_ => throw new ArgumentException
						(
							$"Object must be a {nameof(Angle<>)}.",
							nameof(@object)
						)
				};
	}