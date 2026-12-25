using Mikita.Graphics.Colors;

namespace Mikita.Test.Graphics.Colors;

public static class ColorTest
	{
		[Fact]
		public static void TransparentHasZeroChannels()
			{
				var zeroByte = (byte) 0;
				var zeroUInt = 0u;

				Color<byte>.Transparent.ShouldBe
					(
						Color.With
							(
								red: zeroByte,
								green: zeroByte,
								blue: zeroByte,
								alpha: zeroByte
							)
					);
				Color<uint>.Transparent.ShouldBe
					(
						Color.With
							(
								red: zeroUInt,
								green: zeroUInt,
								blue: zeroUInt,
								alpha: zeroUInt
							)
					);
			}

		[Fact]
		public static void ColorExposesItsChannelValues()
			{
				var color = Color.With
					(
						red: 10u,
						green: 20u,
						blue: 30u,
						alpha: 40u
					);
				color.Red.ShouldBe(10u);
				color.Green.ShouldBe(20u);
				color.Blue.ShouldBe(30u);
				color.Alpha.ShouldBe(40u);
			}

		[Fact]
		public static void ConvertsChannelsBetweenNumericTypes()
			{
				var color = Color.With
					(
						red: (byte) 10,
						green: (byte) 20,
						blue: (byte) 30,
						alpha: (byte) 40
					);

				Color<float>.From(color).ShouldBe
					(
						Color.With
							(
								red: 10f,
								green: 20f,
								blue: 30f,
								alpha: 40f
							)
					);
			}
	}