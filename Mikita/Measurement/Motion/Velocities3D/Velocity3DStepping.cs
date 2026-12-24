using Mikita.Measurement.Motion.Speeds;
using Mikita.Structs.Referring;
using System.Numerics;

namespace Mikita.Measurement.Motion.Velocities3D;

public static class Velocity3DStepping
	{
		extension<T>(IRef<Velocity3D<T>> reference)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public void NormalStep
					(
						Velocity3D<T> to,
						Speed<T> by
					)
					=> reference.Value
						= reference.Value.NormalSteppedTo(to, by);
			}

		extension<T>(Velocity3D<T> from)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public Velocity3D<T> NormalSteppedTo
					(
						Velocity3D<T> to,
						Speed<T> by
					)
					{
						var local = to - from;
						var length = local.Speed;
						if (length.IsZero) return to;
						var normal = local / length.MetersPerSecond;
						return from.SteppedTo
							(
								to,
								normal * by.MetersPerSecond
							);
					}

				public Velocity3D<T> SteppedTo
					(
						Velocity3D<T> to,
						Velocity3D<T> by
					)
					=> Velocity.With
						(
							from.X.StepTo(to.X, by.X),
							from.Y.StepTo(to.Y, by.Y),
							from.Z.StepTo(to.Z, by.Z)
						);
			}
	}