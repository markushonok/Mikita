using System;
using System.Collections.Generic;
using System.Numerics;

namespace Mikita.Measurement.Motion.Speeds;

public readonly partial record struct Speed<T>
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Compares this speed with <paramref name="other"/> by their
		/// meter-per-second readings.
		/// </summary>
		/// <param name="other">The speed to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		public int CompareTo
			(
				Speed<T> other
			)
			=> Comparer<T>.Default.Compare(MetersPerSecond, other.MetersPerSecond);

		/// <summary>
		/// Compares this speed with another value by their meter-per-second
		/// readings. A <see langword="null"/> value sorts after any speed.
		/// </summary>
		/// <param name="object">The value to compare with.</param>
		/// <returns>
		/// A negative value when this reading is lower, zero when the readings
		/// are equal, and a positive value when this reading is higher.
		/// </returns>
		/// <exception cref="ArgumentException">
		/// <paramref name="object"/> is neither <see langword="null"/> nor a
		/// <see cref="Speed{T}"/>.
		/// </exception>
		public int CompareTo
			(
				object? @object
			)
			=> @object switch
				{
					null => 1,
					Speed<T> other => CompareTo(other),
					_ => throw new ArgumentException
						(
							$"Object must be a {nameof(Speed<>)}.",
							nameof(@object)
						)
				};
	}