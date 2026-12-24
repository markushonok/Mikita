using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities2D;

/// <summary>
/// A two-dimensional velocity with a speed along each axis.
/// </summary>
public readonly record struct Velocity2D<T>
	(
		Speed<T> X,
		Speed<T> Y
	)
	where T: struct, INumber<T>;

public static class Velocity2D;