using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities2D;

/// <summary>
/// Provides zero checks for two-dimensional velocities.
/// </summary>
public static class Velocity2DComparison
	{
		extension<T>(Velocity2D<T> velocity)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Determines whether the velocity is zero along both axes.
				/// </summary>
				public bool IsZero
					=> velocity == Velocity2D<T>.Zero;

				/// <summary>
				/// Determines whether at least one axis has nonzero speed.
				/// </summary>
				public bool IsNotZero
					=> velocity != Velocity2D<T>.Zero;
			}
	}