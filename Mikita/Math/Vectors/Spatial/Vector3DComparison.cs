using System.Numerics;

namespace Mikita.Math.Vectors.Spatial;

/// <summary>
/// Provides zero checks for three-dimensional vectors.
/// </summary>
public static class Vector3DComparison
	{
		extension<T>(Vector3D<T> vector)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether at least one component is not zero.
				/// </summary>
				public bool IsNotZero
					=> vector != Vector3D<T>.Zero;

				/// <summary>
				/// Determines whether all three components are zero.
				/// </summary>
				public bool IsZero
					=> vector == Vector3D<T>.Zero;
			}
	}