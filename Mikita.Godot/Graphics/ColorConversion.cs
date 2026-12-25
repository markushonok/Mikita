using Mikita.Graphics.Colors;
using System.Numerics;

namespace Mikita.Godot.Graphics;

using GodotColor = global::Godot.Color;

public static class ColorConversion
	{
		public static GodotColor ToGodot<T>
			(
				this Color<T> color
			)
			where T: struct, INumber<T>, IUnsignedNumber<T>, IMinMaxValue<T>
			{
				var maximum = double.CreateChecked(T.MaxValue);
				return new
					(
						Normalize(color.Red, maximum),
						Normalize(color.Green, maximum),
						Normalize(color.Blue, maximum),
						Normalize(color.Alpha, maximum)
					);

				static float Normalize(T channel, double maximum)
					=> (float) (double.CreateChecked(channel) / maximum);
			}
	}