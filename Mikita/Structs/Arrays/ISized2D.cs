using Mikita.Math.Sizes;

namespace Mikita.Structs.Arrays;

public interface ISized2D<T>
	where T: struct
	{
		Size2D<T> Size { get; }
	}