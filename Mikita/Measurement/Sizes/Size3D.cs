using Mikita.Measurement.Lengths;
using System.Numerics;

namespace Mikita.Measurement.Sizes;

public readonly record struct Size3D<T>
	(
		Length<T> Width,
		Length<T> Height,
		Length<T> Depth
	)
	where T: struct, INumber<T>;