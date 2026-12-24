using Mikita.Measurement.Angles;
using System.Numerics;

namespace Mikita.Measurement.Rotations.EulerAngles;

public readonly record struct EulerAngle<T>
	(
		Angle<T> X,
		Angle<T> Y,
		Angle<T> Z
	)
	where T: struct, INumber<T>, IFloatingPointConstants<T>;