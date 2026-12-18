using System.Numerics;

namespace Mikita.Math.Functions;

public static class Ease
	{
		public static T Linear<T>(T x) => x;

		public static T OutCubic<T>(T x)
			where T: INumber<T>, IFloatingPointIeee754<T>
			=> T.One - T.Pow(T.One - x, T.CreateChecked(3));

		/// <summary>
		/// Eases progress in [0, 1] with zero slope at both ends.
		/// The input is used as supplied.
		/// </summary>
		public static T SmoothStep<T>(T x)
			where T: IFloatingPointIeee754<T>
			=> x * x * (T.CreateChecked(3) - T.CreateChecked(2) * x);
	}