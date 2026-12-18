using Godot;
using Mikita.Math.Vectors;
using Mikita.Math.Vectors.Planar;
using System.Numerics;
using Vector = Mikita.Math.Vectors.Vector;
using Vector2 = Godot.Vector2;

namespace Mikita.Godot.Math.Vectors;

public static class VectorConversion2D
	{
		public static Vector2D<float> ToMikita
			(
				this Vector2 vector
			)
			=> Vector.PointingTo(vector.X, vector.Y);

		public static ValueVector2D<float> ToMikitaValue
			(
				this Vector2 vector
			)
			=> ValueVector.PointingTo(vector.X, vector.Y);

		public static Vector2 ToGodot<T>
			(
				this IVector2D<T> vector
			)
			where T: INumber<T>, IRootFunctions<T>
			=> new
				(
					float.CreateChecked(vector.X),
					float.CreateChecked(vector.Y)
				);
	}