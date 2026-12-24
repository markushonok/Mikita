using System.Numerics;

namespace Mikita.Graphics.Colors;

/// <summary>
/// A color with red, green, blue, and alpha channels.
/// </summary>
public readonly record struct Color<T>
	(
		T Red,
		T Green,
		T Blue,
		T Alpha
	)
	where T: struct, INumber<T>;

public static class Color;