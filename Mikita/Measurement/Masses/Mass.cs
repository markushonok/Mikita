using System;
using System.Globalization;
using System.Numerics;

namespace Mikita.Measurement.Masses;

/// <summary>
/// A mass expressed as a numeric kilogram reading.
/// </summary>
/// <remarks>
/// Equality and ordering compare kilogram readings. Arithmetic operates on the
/// numeric kilogram scalar without unit conversion.
/// </remarks>
public readonly partial record struct Mass<T>
	(
		T Kilograms
	)
	: IComparable<Mass<T>>, IComparable, IFormattable
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Returns the kilogram reading followed by the <c>kg</c> unit, formatted
		/// for the current culture.
		/// </summary>
		public override string ToString()
			=> ToString(format: null, CultureInfo.CurrentCulture);

		/// <summary>
		/// Returns the kilogram reading followed by the <c>kg</c> unit, using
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
		/// Returns the kilogram reading followed by the <c>kg</c> unit, formatted
		/// with the specified numeric format and culture.
		/// </summary>
		/// <param name="format">
		/// The numeric format string applied to the kilogram reading, or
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
			=> $"{Kilograms.ToString(format, provider)} kg";
	}

public static class Mass;