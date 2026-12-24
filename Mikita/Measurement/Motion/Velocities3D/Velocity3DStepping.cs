using Mikita.Measurement.Motion.Speeds;
using Mikita.Measurement.Motion.Velocities2D;
using Mikita.Structs.Referring;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

public static class Velocity3DStepping
	{
		extension<T>(IRef<IVelocity3D<T>> reference)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public void NormalStep
					(
						IVelocity3D<T> to,
						Speed<T> by
					)
					=> reference.Value
						= reference.Value.NormalSteppedTo(to, by);
			}

		extension<T>(IVelocity3D<T> from)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public IVelocity3D<T> NormalSteppedTo
					(
						IVelocity3D<T> to,
						Speed<T> by
					)
					{
						var local = to - from;
						var length = local.Speed;
						if (length.Equals(Speed<T>.Zero)) return to;
						var normal = local / length.MetersPerSecond;
						return from.SteppedTo
							(
								to,
								normal * by.MetersPerSecond
							);
					}

				public Velocity3D<T> SteppedTo
					(
						IVelocity3D<T> to,
						IVelocity3D<T> by
					)
					=> Velocity.Of
						(
							from.X.StepTo(to.X, by.X),
							from.Y.StepTo(to.Y, by.Y),
							from.Z.StepTo(to.Z, by.Z)
						);
			}
	}