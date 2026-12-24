using System;
using System.Globalization;
using System.Numerics;

namespace Mikita.Measurement.Temperatures;

/// <summary>
/// A temperature expressed as a numeric Kelvin reading.
/// </summary>
/// <remarks>
/// Equality and ordering compare Kelvin readings. Arithmetic uses the numeric
/// Kelvin scalar and does not represent a separate temperature-difference
/// quantity.
/// </remarks>
/// <param name="Kelvin">
/// The absolute temperature reading, measured from absolute zero.
/// </param>
public readonly partial record struct Temperature<T>
	(
		T Kelvin
	)
	: IComparable<Temperature<T>>, IComparable, IFormattable
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Returns the Kelvin reading followed by the <c>K</c> unit, formatted
		/// for the current culture.
		/// </summary>
		public override string ToString()
			=> ToString(format: null, CultureInfo.CurrentCulture);

		/// <summary>
		/// Returns the Kelvin reading followed by the <c>K</c> unit, using
		/// <paramref name="provider"/> for culture-specific formatting.
		/// </summary>
		/// <param name="provider">
		/// The culture-specific formatting information, or <see langword="null"/>
		/// to use the current culture.
		/// </param>
		public string ToString
			(
				IFormatProvider? provider
			)
			=> ToString(format: null, provider);

		/// <summary>
		/// Returns the Kelvin reading followed by the <c>K</c> unit, formatted
		/// with the specified numeric format and culture.
		/// </summary>
		/// <param name="format">
		/// The numeric format string applied to the Kelvin reading, or
		/// <see langword="null"/> to use the default format.
		/// </param>
		/// <param name="provider">
		/// The culture-specific formatting information, or <see langword="null"/>
		/// to use the current culture.
		/// </param>
		public string ToString
			(
				string? format,
				IFormatProvider? provider
			)
			=> Kelvin.ToString(format, provider) + " K";
	}

public static class Temperature;