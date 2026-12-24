using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities2D;

public interface IVelocity2D<T>
	where T: struct, INumber<T>
	{
		Speed<T> X { get; }

		Speed<T> Y { get; }
	}