using Mikita.Graphics.Colors;

namespace Mikita.Test.Graphics.Colors;

public static class ColorTest
	{
		[Fact]
		public static void TransparentHasZeroChannels()
			{
				Color<byte>.Transparent.ShouldBe
					(
						new Color<byte>
							(
								Red: 0,
								Green: 0,
								Blue: 0,
								Alpha: 0
							)
					);
				Color<uint>.Transparent.ShouldBe
					(
						new Color<uint>
							(
								Red: 0,
								Green: 0,
								Blue: 0,
								Alpha: 0
							)
					);
			}

		[Fact]
		public static void ColorExposesItsChannelValues()
			{
				var color = new Color<uint>
					(
						Red: 10,
						Green: 20,
						Blue: 30,
						Alpha: 40
					);
				color.Red.ShouldBe(10u);
				color.Green.ShouldBe(20u);
				color.Blue.ShouldBe(30u);
				color.Alpha.ShouldBe(40u);
			}
	}