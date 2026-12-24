using System;
using System.Globalization;
using System.Numerics;

namespace Mikita.Measurement.Lengths;

/// <summary>
/// A length expressed as a numeric meter reading.
/// </summary>
/// <remarks>
/// Equality and ordering compare meter readings. Arithmetic operates on the
/// numeric meter scalar without unit conversion.
/// </remarks>
public readonly partial record struct Length<T>
	(
		T Meters
	)
	: IComparable<Length<T>>, IComparable, IFormattable
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Returns the meter reading followed by the <c>m</c> unit, formatted
		/// for the current culture.
		/// </summary>
		public override string ToString()
			=> ToString(format: null, CultureInfo.CurrentCulture);

		/// <summary>
		/// Returns the meter reading followed by the <c>m</c> unit, using
		/// <paramref name="provider"/> for culture-specific formatting.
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
		/// Returns the meter reading followed by the <c>m</c> unit, formatted
		/// with the specified numeric format and culture.
		/// </summary>
		/// <param name="format">
		/// The numeric format string applied to the meter reading, or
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
			=> $"{Meters.ToString(format, provider)} m";
	}

public static class Length;