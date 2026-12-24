using Mikita.Math.Indices;
using Mikita.Math.Sizes;
using Index = Mikita.Math.Indices.Index;

namespace Mikita.Test.Math;

public static class IndexTest
	{
		[Fact]
		public static void ExposesItsCoordinates()
			{
				var index = Index.Of(x: 2, y: 3);

				index.X.ShouldBe(2);
				index.Y.ShouldBe(3);
			}

		[Fact]
		public static void InlinesRowMajorOrder()
			{
				var index = Index.Of(x: 2, y: 1);
				var size = Size.Of(x: 4, y: 3);

				index.InlineTo(size).ShouldBe(6);
			}

		[Fact]
		public static void EnumeratesEveryIndexInSize()
			{
				var size = Size.Of(x: 2, y: 2);

				Index.EachIn(size).ToArray().ShouldBe
					(
						new[]
							{
								Index.Of(x: 0, y: 0),
								Index.Of(x: 1, y: 0),
								Index.Of(x: 0, y: 1),
								Index.Of(x: 1, y: 1)
							}
					);
			}

		[Fact]
		public static void BoxEnumeratesRegionFromPosition()
			{
				var size = Size.Of(x: 2, y: 2);

				IndexBox.With(position: Index.Of(x: 1, y: 1), size)
					.ToArray()
					.ShouldBe
						(
							new[]
								{
									Index.Of(x: 1, y: 1),
									Index.Of(x: 1, y: 2),
									Index.Of(x: 2, y: 1),
									Index.Of(x: 2, y: 2)
								}
						);
			}
	}