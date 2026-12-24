using Mikita.Math.Indices;
using Mikita.Math.Sizes;

namespace Mikita.Structs.Arrays;

public sealed class Array2D<T>
	(
		T[] source,
		Size2D<int> size
	)
	: IArray2D<T>
	{
		public Size2D<int> Size
			=> size;

		public T this[Index2D index]
			{
				get => source[Inlined(index)];
				set => source[Inlined(index)] = value;
			}

		private int Inlined(Index2D index)
			=> index.InlineTo(size);
	}