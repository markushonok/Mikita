using Mikita.Generation.Nulls;
using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Test.Nulls;

public static class NullAssertionTest
	{
		[Fact]
		public static void NullForgivingAtEndWarns()
			{
				var source = Source("NullForgivingAtEndWarns.res.cs");

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0013");
				diagnostic.Severity.ShouldBe(DiagnosticSeverity.Warning);
				diagnostic.GetMessage().ShouldBe
					(
						MessageSource.Instance
							.TextWith
								(
									"Nulls/Messages.ftl",
									"mik0013-message"
								)
					);
			}

		[Fact]
		public static void NullForgivingBeforeMemberAccessIsAllowed()
			{
				var source = Source("NullForgivingBeforeMemberAccessIsAllowed.res.cs");

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullForgivingBeforeConditionalAccessWarns()
			{
				var source = Source("NullForgivingBeforeConditionalAccessWarns.res.cs");

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0013");
			}

		[Fact]
		public static void NullForgivingBeforeCastWarns()
			{
				var source = Source("NullForgivingBeforeCastWarns.res.cs");

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0013");
			}

		[Fact]
		public static void NullAssertAtEndIsAllowed()
			{
				var source = Source("NullAssertAtEndIsAllowed.res.cs");

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullAssertBeforeInstanceMemberAccessWarns()
			{
				var source = Source("NullAssertBeforeInstanceMemberAccessWarns.res.cs");

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0014");
				diagnostic.Severity.ShouldBe(DiagnosticSeverity.Warning);
				diagnostic.GetMessage().ShouldBe
					(
						MessageSource.Instance
							.TextWith
								(
									"Nulls/Messages.ftl",
									"mik0014-message"
								)
					);
			}

		[Fact]
		public static void StaticNullAssertBeforeInstanceMemberAccessWarns()
			{
				var source = Source
					(
						"StaticNullAssertBeforeInstanceMemberAccessWarns.res.cs"
					);

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0014");
			}

		[Fact]
		public static void NullAssertBeforeCastIsAllowed()
			{
				var source = Source("NullAssertBeforeCastIsAllowed.res.cs");

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullRefAssertInsideExpressionIsAllowed()
			{
				var source = Source("NullRefAssertInsideExpressionIsAllowed.res.cs");

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullForgivingBeforeExtensionAccessWarns()
			{
				var source = Source("NullForgivingBeforeExtensionAccessWarns.res.cs");

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0013");
			}

		[Fact]
		public static void NullAssertBeforeExtensionAccessIsAllowed()
			{
				var source = Source("NullAssertBeforeExtensionAccessIsAllowed.res.cs");

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		private static string Source(string name)
			=> TestCompilation.Files.At("Nulls/Sources/" + name);
	}