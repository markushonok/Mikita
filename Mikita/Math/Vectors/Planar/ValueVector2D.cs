namespace Mikita.Math.Vectors.Planar;

public readonly record struct ValueVector2D<T>
	(
		T X,
		T Y
	)
	: IVector2D<T>
	where T: struct;