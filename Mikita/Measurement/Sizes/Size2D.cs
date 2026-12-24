using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Sizes;

public readonly record struct Size2D<T>
	(
		Length<T> Width,
		Length<T> Height
	)
	where T: struct, INumber<T>;