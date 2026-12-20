namespace Mikita.Math.Vectors.Spatial;

public readonly partial record struct ValueVector3D<T>
	{
		public static ValueVector3D<T> Zero
			=> new
				(
					X: default,
					Y: default,
					Z: default
				);
	}

public readonly partial record struct ValueVector3D<T>
	(
		T X,
		T Y,
		T Z
	)
	: IVector3D<T>
	where T: struct;