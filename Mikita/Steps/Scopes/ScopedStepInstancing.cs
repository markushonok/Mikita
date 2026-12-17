using Mikita.Routines;
using Mikita.Steps.Walking;
using Mikita.Structs.Referring;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Mikita.Steps.Scopes;

/// <summary>Provides scoped step compositions.</summary>
/// <remarks>
/// Initializer overloads pass the result to the pattern without a null check.
/// The same T preserves the result's nullability in the pattern parameter.
/// Overloads with an explicit reference require it to hold a non-null value
/// when the pattern is created. Initializing an explicit reference resets it
/// when undone.
/// </remarks>
public static class ScopedStepInstancing
	{
		extension(Step)
			{
				/// <summary>
				/// Owns a cancellable acquisition, releasing its result after the
				/// pattern is undone or fails.
				/// </summary>
				public static IAsyncStep NewScoped<T>
					(
						CancellableTask<T> initialize,
						Func<T, Task> release,
						Func<T, IAsyncStep> pattern,
						CancellationToken cancel
					)
					{
						var value = Ref.To<T>(default!);
						return Walk.Of
							(
								[
									Step.That
										(
											async token => value.SetTo
												(
													await initialize(token)
												),
											() => release(value.Value),
											cancel
										),
									Step.NewScoped
										(
											() => Task.FromResult(value.Value),
											pattern
										)
								],
								cancel
							);
					}

				/// <summary>
				/// Owns a cancellable acquisition for the pattern lifetime. The
				/// acquired value needs no release after the pattern is undone or
				/// fails.
				/// </summary>
				public static IAsyncStep NewScoped<T>
					(
						CancellableTask<T> initialize,
						Func<T, IAsyncStep> pattern,
						CancellationToken cancel
					)
					=> Step.NewScoped
						(
							initialize,
							release: x => Task.CompletedTask,
							pattern,
							cancel
						);

				public static IAsyncStep NewScoped<T>
					(
						CancellableTask<T> initialize,
						Func<T, IAsyncStep> pattern
					)
					=> Step.NewScoped
						(
							() => initialize(),
							pattern
						);

				public static IAsyncStep NewScoped<T>
					(
						Func<Task<T>> initialize,
						Func<T, IAsyncStep> pattern
					)
					=> new ScopedStep<T>
						(
							pattern,
							current: Ref<IAsyncStep>.Null,
							value: initialize
						);

				public static IAsyncStep NewScoped<T>
					(
						Func<Task<T>> initialize,
						IRef<T?> value,
						Func<T, IAsyncStep> pattern
					)
					=> Walk.Of
						([
							value.SetOf(initialize),
							Step.NewScoped(value, pattern)
						]);

				public static IAsyncStep NewScoped<T>
					(
						Func<T> initialize,
						Func<T, IAsyncStep> pattern
					)
					=> Step.NewScoped
						(
							() => Task.FromResult(initialize()),
							pattern
						);

				public static IAsyncStep NewScoped<T>
					(
						Func<T> initialize,
						IRef<T?> value,
						Func<T, IAsyncStep> pattern
					)
					=> Walk.Of
						([
							value.SetOf(initialize).AsAsync,
							Step.NewScoped(value, pattern)
						]);

				public static IAsyncStep NewScoped<T>
					(
						IRef<T?> value,
						Func<T, IAsyncStep> pattern
					)
					=> new ScopedStep<T>
						(
							pattern,
							current: Ref<IAsyncStep>.Null,
							() => Task.FromResult(value.NotNull().Value)
						);
			}
	}