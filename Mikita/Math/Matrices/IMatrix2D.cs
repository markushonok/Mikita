namespace Mikita.Math.Matrices;

/// <summary>
/// A two-dimensional matrix of elements accessible by column and row.
/// </summary>
public interface IMatrix2D<out T>
	{
		/// <summary>
		/// Gets the element at the specified column and row.
		/// </summary>
		T this[int x, int y] { get; }
	}