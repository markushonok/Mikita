using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Positions;

public readonly record struct Position2D<T>
	(
		Length<T> X,
		Length<T> Y
	)
	where T: struct, INumber<T>;