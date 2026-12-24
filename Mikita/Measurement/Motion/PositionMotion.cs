using Mikita.Measurement.Motion.Velocities3D;
using Mikita.Measurement.Positions;
using Mikita.Observation.Change;
using Mikita.Structs.Referring;
using System;
using System.Numerics;

namespace Mikita.Measurement.Motion;

public static class PositionMotion
	{
		extension<T>(IShown<Position3D<T>> position)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public void MoveWith
					(
						IVelocity3D<T> velocity,
						TimeSpan duration
					)
					=> position.AsRef.MoveWith(velocity, duration);
			}

		extension<T>(IRef<Position3D<T>> position)
			where T: struct, INumber<T>, IRootFunctions<T>
			{
				public void MoveWith
					(
						IVelocity3D<T> velocity,
						TimeSpan duration
					)
					=> position.Value += velocity * duration;
			}
	}