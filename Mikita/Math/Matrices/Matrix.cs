namespace Mikita.Math.Matrices;

public static class Matrix
	{
		/// <summary>
		/// Creates a matrix backed by <paramref name="array"/>.
		/// </summary>
		public static IMatrix2D<T> With<T>
			(
				T[,] array
			)
			where T: struct
			=> new Matrix2D<T>(array);
	}