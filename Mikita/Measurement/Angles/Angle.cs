using System;
using System.Globalization;
using System.Numerics;

namespace Mikita.Measurement.Angles;

/// <summary>
/// An angle expressed as a numeric radian reading.
/// </summary>
/// <remarks>
/// Equality and ordering compare radian readings. One full turn equals
/// 2π radians.
/// </remarks>
public readonly partial record struct Angle<T>
	(
		T InRadians
	)
	: IComparable<Angle<T>>, IComparable, IFormattable
	where T: struct, INumber<T>, IFloatingPointConstants<T>
	{
		/// <summary>
		/// Returns the angle in degrees followed by the <c>°</c> symbol,
		/// formatted for the current culture.
		/// </summary>
		public override string ToString()
			=> ToString(format: null, CultureInfo.CurrentCulture);

		/// <summary>
		/// Returns the angle in degrees followed by the <c>°</c> symbol, using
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
		/// Returns the angle in degrees followed by the <c>°</c> symbol,
		/// formatted with the specified numeric format and culture.
		/// </summary>
		/// <param name="format">
		/// The numeric format string applied to the degree reading, or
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
			=> $"{this.Degrees.ToString(format, provider)}°";
	}

public static class Angle;