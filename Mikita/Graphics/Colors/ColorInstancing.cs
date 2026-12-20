using System.Numerics;

namespace Mikita.Graphics.Colors;

public static class ColorInstancing
	{
		extension<T>(Color<T>)
			where T: INumber<T>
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