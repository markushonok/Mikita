using System;
using System.Globalization;
using System.Numerics;

namespace Mikita.Measurement.Motion.Accelerations;

/// <summary>
/// An acceleration expressed as a numeric meter-per-second-squared reading.
/// </summary>
/// <remarks>
/// Equality and ordering compare meter-per-second-squared readings. Arithmetic
/// operates on the numeric scalar without unit conversion.
/// </remarks>
public readonly partial record struct Acceleration<T>
	(
		T MetersPerSecondSquared
	)
	: IComparable<Acceleration<T>>, IComparable, IFormattable
	where T: struct, INumber<T>
	{
		/// <summary>
		/// Returns the meter-per-second-squared reading followed by the
		/// <c>m/s²</c> unit, formatted for the current culture.
		/// </summary>
		public override string ToString()
			=> ToString(format: null, CultureInfo.CurrentCulture);

		/// <summary>
		/// Returns the meter-per-second-squared reading followed by the
		/// <c>m/s²</c> unit, using <paramref name="provider"/> for
		/// culture-specific formatting.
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
		/// Returns the meter-per-second-squared reading followed by the
		/// <c>m/s²</c> unit, formatted with the specified numeric format and
		/// culture.
		/// </summary>
		/// <param name="format">
		/// The numeric format string applied to the reading, or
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
			=> $"{MetersPerSecondSquared.ToString(format, provider)} m/s²";
	}

public static class Acceleration;