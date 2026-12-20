namespace Mikita.Graphics.Colors;

public readonly record struct Color<T>
	(
		T Red,
		T Green,
		T Blue,
		T Alpha
	)
	: IColor<T>;