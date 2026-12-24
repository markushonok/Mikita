using Mikita.Measurement.Positions;
using System.Numerics;
using Vector3 = Godot.Vector3;

namespace Mikita.Godot.Measurement.Positions;

public static class Position3DConversion
	{
		public static Vector3 ToGodot<T>
			(
				this Position3D<T> position
			)
			where T: struct, INumber<T>
			=> new
				(
					float.CreateChecked(position.X.Meters),
					float.CreateChecked(position.Y.Meters),
					float.CreateChecked(position.Z.Meters)
				);
	}