using Mikita.Measurement.Motion.Speeds;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

public sealed partial class Velocity3D<T>
	(
		Speed<T> x,
		Speed<T> y,
		Speed<T> z
	) 
	: IVelocity3D<T>
	where T: struct, INumber<T>
	{
		public Speed<T> X => x;

		public Speed<T> Y => y;

		public Speed<T> Z => z;
	}