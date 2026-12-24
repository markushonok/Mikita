using System;
using System.Globalization;
using System.Numerics;

namespace Mikita.Measurement.Motion.Speeds;

/// <summary>
/// A speed expressed as a numeric meter-per-second reading.
/// </summary>
/// <remarks>
/// Equality and ordering compare meter-per-second readings. Arithmetic
/// operates on the numeric meter-per-second scalar without unit conversion.
/// </remarks>
public readonly partial record struct Speed<T>
	(
		T MetersPerSecond
	)
	: IComparable<Speed<T>>, IComparable, IFormattable
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Returns the meter-per-second reading followed by the <c>m/s</c>
		/// unit, formatted for the current culture.
		/// </summary>
		public override string ToString()
			=> ToString(format: null, CultureInfo.CurrentCulture);

		/// <summary>
		/// Returns the meter-per-second reading followed by the <c>m/s</c>
		/// unit, using <paramref name="provider"/> for culture-specific
		/// formatting.
		/// </summary>
		/// <param name="provider">
		/// The culture-specific formatting information, or
		/// <see langword="null"/> to use the current culture.
		/// </param>
		public string ToString
			(
				IFormatProvider? provider
			)
			=> ToString(format: null, provider);

		/// <summary>
		/// Returns the meter-per-second reading followed by the <c>m/s</c>
		/// unit, formatted with the specified numeric format and culture.
		/// </summary>
		/// <param name="format">
		/// The numeric format string applied to the meter-per-second reading, or
		/// <see langword="null"/> to use the default format.
		/// </param>
		/// <param name="provider">
		/// The culture-specific formatting information, or
		/// <see langword="null"/> to use the current culture.
		/// </param>
		public string ToString
			(
				string? format,
				IFormatProvider? provider
			)
			=> $"{MetersPerSecond.ToString(format, provider)} m/s";
	}

public static class Speed;