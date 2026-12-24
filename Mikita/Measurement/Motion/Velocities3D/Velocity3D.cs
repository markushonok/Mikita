using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

/// <summary>
/// A three-dimensional velocity with a speed along each axis.
/// </summary>
public readonly record struct Velocity3D<T>
	(
		Speed<T> X,
		Speed<T> Y,
		Speed<T> Z
	)
	where T: struct, INumber<T>;