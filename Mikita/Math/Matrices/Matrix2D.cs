namespace Mikita.Math.Matrices;

/// <summary>
/// A two-dimensional matrix backed by an array.
/// </summary>
public sealed class Matrix2D<T>
	(
		T[,] source
	)
	: IMatrix2D<T>
	where T: struct
	{
		public T this[int x, int y]
			=> source[x, y];
	}