using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Positions;

public readonly record struct Position3D<T>
	(
		Length<T> X,
		Length<T> Y,
		Length<T> Z
	)
	where T: struct, INumber<T>;