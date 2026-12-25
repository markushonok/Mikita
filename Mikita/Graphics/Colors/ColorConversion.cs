using System.Numerics;

namespace Mikita.Graphics.Colors;

/// <summary>
/// Converts colors between numeric types.
/// </summary>
public static class ColorConversion
	{
		extension<T>(Color<T>)
			where T: struct, INumber<T>
			{
				/// <summary>
				/// Creates a color whose channels are the channels of
				/// <paramref name="color"/> converted to
				/// <typeparamref name="T"/>.
				/// </summary>
				public static Color<T> From<TSource>
					(
						Color<TSource> color
					)
					where TSource: struct, INumber<TSource>
					=> Color.With
						(
							T.CreateChecked(color.Red),
							T.CreateChecked(color.Green),
							T.CreateChecked(color.Blue),
							T.CreateChecked(color.Alpha)
						);
			}
	}