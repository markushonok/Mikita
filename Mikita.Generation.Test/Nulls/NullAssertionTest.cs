using Mikita.Generation.Nulls;
using Mikita.Generation.Texts;
using Microsoft.CodeAnalysis;

namespace Mikita.Generation.Test.Nulls;

public static class NullAssertionTest
	{
		[Fact]
		public static void NullForgivingAtEndWarns()
			{
				const string source
					= """
						using Mikita.Nulls;

						static class Sample
							{
								static string Read(string? value)
									=> value!;
							}
						""";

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
				const string source
					= """
						static class Sample
							{
								static int Read(string? value)
									=> (value!).Length;
							}
						""";

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullForgivingBeforeConditionalAccessWarns()
			{
				const string source
					= """
						static class Sample
							{
								static int? Read(string? value)
									=> value!?.Length;
							}
						""";

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0013");
			}

		[Fact]
		public static void NullForgivingBeforeCastWarns()
			{
				const string source
					= """
						static class Sample
							{
								static object? Read(string? value)
									=> (object?) value!;
							}
						""";

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0013");
			}

		[Fact]
		public static void NullAssertAtEndIsAllowed()
			{
				const string source
					= """
						using Mikita.Nulls;

						static class Sample
							{
								static string Read(string? value)
									{
										Consume(value.NotNull());
										return value.NotNull();
									}

								static void Consume(string value)
									{}
							}
						""";

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullAssertBeforeInstanceMemberAccessWarns()
			{
				const string source
					= """
						using Mikita.Nulls;

						static class Sample
							{
								static int Read(string? value)
									=> value.NotNull().Length;
							}
						""";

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
				const string source
					= """
						using Mikita.Nulls;

						static class Sample
							{
								static int Read(string? value)
									=> NullAssert.NotNull(value).Length;
							}
						""";

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0014");
			}

		[Fact]
		public static void NullAssertBeforeCastIsAllowed()
			{
				const string source
					= """
						using Mikita.Nulls;

						static class Sample
							{
								static object? Read(string? value)
									=> (object?) value.NotNull();
							}
						""";

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullRefAssertInsideExpressionIsAllowed()
			{
				const string source
					= """
						using Mikita.Nulls;
						using Mikita.Structs.Referring;

						static class Sample
							{
								static string Read(IRef<string?> value)
									=> value.NotNull().Value.NotNull();
							}
						""";

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}

		[Fact]
		public static void NullForgivingBeforeExtensionAccessWarns()
			{
				const string source
					= """
						static class Sample
							{
								static int Read(string? value)
									=> value!.LengthPlusOne;
							}

						static class TextExtensions
							{
								extension(string value)
									{
										public int LengthPlusOne
											=> value.Length + 1;
									}
							}
						""";

				var diagnostic = TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldHaveSingleItem();

				diagnostic.Id.ShouldBe("MIK0013");
			}

		[Fact]
		public static void NullAssertBeforeExtensionAccessIsAllowed()
			{
				const string source
					= """
						using Mikita.Nulls;

						static class Sample
							{
								static int Read(string? value)
									=> value.NotNull().LengthPlusOne;
							}

						static class TextExtensions
							{
								extension(string value)
									{
										public int LengthPlusOne
											=> value.Length + 1;
									}
							}
						""";

				TestCompilation
					.Analyze<NullAssertionAnalyzer>(source)
					.ShouldBeEmpty();
			}
	}