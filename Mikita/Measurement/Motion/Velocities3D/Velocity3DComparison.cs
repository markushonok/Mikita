using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

/// <summary>
/// Provides zero checks for three-dimensional velocities.
/// </summary>
public static class Velocity3DComparison
	{
		extension<T>(Velocity3D<T> velocity)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether at least one axis has nonzero speed.
				/// </summary>
				public bool IsNotZero
					=> velocity != Velocity3D<T>.Zero;

				/// <summary>
				/// Determines whether the velocity is zero along all axes.
				/// </summary>
				public bool IsZero
					=> velocity == Velocity3D<T>.Zero;
			}
	}