using System.Numerics;

namespace Mikita.Math.Vectors.Spatial;

public static class Vector3DInstancing
	{
		extension<T>(Vector3D<T>)
			where T: struct, INumber<T>
			{
				public static Vector3D<T> Zero
					=> Vector3D.Of(component: T.Zero);
			}

		extension(Vector3D)
			{
				public static Vector3D<T> Of<T>(T component)
					where T: struct
					=> new
						(
							X: component,
							Y: component,
							Z: component
						);
			}
	}