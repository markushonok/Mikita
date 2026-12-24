using System.Numerics;

namespace Mikita.Math.Vectors.Planar;

/// <summary>
/// Provides zero checks for two-dimensional vectors.
/// </summary>
public static class Vector2DComparison
	{
		extension<T>(Vector2D<T> vector)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether both components are zero.
				/// </summary>
				public bool IsZero
					=> vector == Vector2D<T>.Zero;

				/// <summary>
				/// Determines whether at least one component is not zero.
				/// </summary>
				public bool IsNotZero
					=> vector != Vector2D<T>.Zero;
			}
	}