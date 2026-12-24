using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

public interface IVelocity3D<T>
	where T: struct, INumber<T>
	{
		Speed<T> X { get; }

		Speed<T> Y { get; }

		Speed<T> Z { get; }
	}