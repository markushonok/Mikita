using System.Numerics;

namespace Mikita.Graphics.Colors;

public static class ColorInstancing
	{
		extension<T>(Color)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a color from channel readings.
				/// </summary>
				public static Color<T> With
					(
						T red,
						T green,
						T blue,
						T alpha
					)
					=> new(red, green, blue, alpha);
			}

		extension<T>(Color<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// The absence of visible color: all channels are zero.
				/// </summary>
				public static Color<T> Transparent
					=> new
						(
							Red: T.Zero,
							Green: T.Zero,
							Blue: T.Zero,
							Alpha: T.Zero
						);
			}
	}