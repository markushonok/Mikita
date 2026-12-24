using System;
using System.Globalization;

namespace Mikita.Measurement.Rotations.Quaternions;

/// <summary>
/// A rotation represented by four quaternion components.
/// </summary>
/// <remarks>
/// Equality compares all four components. Ordering is lexicographic by W, then
/// X, then Y, then Z.
/// </remarks>
public readonly partial record struct Quaternion<T>
	(
		T W,
		T X,
		T Y,
		T Z
	)
	: IComparable<Quaternion<T>>, IComparable, IFormattable
	where T: struct
	{
		/// <summary>
		/// Returns the W, X, Y, and Z components in that order, enclosed in
		/// parentheses and formatted for the current culture.
		/// </summary>
		public override string ToString()
			=> ToString(format: null, CultureInfo.CurrentCulture);

		/// <summary>
		/// Returns the W, X, Y, and Z components in that order, enclosed in
		/// parentheses and formatted for <paramref name="provider"/>.
		/// </summary>
		/// <param name="provider">
		/// The culture-specific formatting information, or <see langword="null"/>
		/// to use the current culture.
		/// </param>
		public string ToString
			(
				IFormatProvider? provider
			)
			=> string.Format
				(
					provider,
					format: "({0}, {1}, {2}, {3})",
					W, X, Y, Z
				);

		/// <summary>
		/// Returns the W, X, Y, and Z components in that order, enclosed in
		/// parentheses and formatted with the specified numeric format and
		/// culture.
		/// </summary>
		/// <param name="format">
		/// The numeric format applied to each component, or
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
			=> string.Format
				(
					provider,
					FormatText(format),
					W, X, Y, Z
				);

		private static string FormatText
			(
				string? format
			)
			=> format is null
				? "({0}, {1}, {2}, {3})"
				: $"({{0:{format}}}, {{1:{format}}}, {{2:{format}}}, {{3:{format}}})";
	}

public static class Quaternion;