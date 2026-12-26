using Mikita.Measurement.Angles;
using Mikita.Measurement.Rotations.EulerAngles;
using Mikita.Measurement.Rotations.Quaternions;
using System.Numerics;
using Quaternion = Mikita.Measurement.Rotations.Quaternions.Quaternion;

namespace Mikita.Measurement.Rotations;

/// <summary>
/// Converts rotations between Euler angles and quaternions.
/// </summary>
public static class RotationConversion
	{
		extension<T>(EulerAngle<T> rotation)
			where T: struct, IFloatingPointIeee754<T>
			{
				/// <summary>
				/// Converts an Euler rotation to a unit quaternion. X is pitch,
				/// Y is yaw, and Z is roll in YXZ order.
				/// </summary>
				public Quaternion<T> ToQuaternionYxz()
					{
						var half = T.One / T.CreateChecked(2);
						var (sx, cx) = T.SinCos
							(
								rotation.X.InRadians * half
							);
						var (sy, cy) = T.SinCos
							(
								rotation.Y.InRadians * half
							);
						var (sz, cz) = T.SinCos
							(
								rotation.Z.InRadians * half
							);
						var pitch = Quaternion.With
							(
								w: cx,
								x: sx,
								y: T.Zero,
								z: T.Zero
							);
						var yaw = Quaternion.With
							(
								w: cy,
								x: T.Zero,
								y: sy,
								z: T.Zero
							);
						var roll = Quaternion.With
							(
								w: cz,
								x: T.Zero,
								y: T.Zero,
								z: sz
							);
						return (yaw * pitch * roll).Normalized;
					}
			}

		extension<T>(Quaternion<T> quaternion)
			where T: struct, IFloatingPointIeee754<T>
			{
				/// <summary>
				/// Converts a unit quaternion to Euler angles. X is pitch, Y is
				/// yaw, and Z is roll in YXZ order. When the cosine of pitch is
				/// at most <paramref name="gimbalTolerance"/>, roll is zero and
				/// yaw carries the available horizontal rotation.
				/// </summary>
				public EulerAngle<T> ToEulerYxz
					(
						T gimbalTolerance
					)
					{
						var matrix = RotationMatrix<T>.From(quaternion);
						var sinPitch = T.Clamp
							(
								-matrix.ZAxis.Y,
								-T.One,
								T.One
							);
						var cosPitch = T.Sqrt
							(
								T.Max
									(
										T.Zero,
										T.One - sinPitch * sinPitch
									)
							);
						var pitch = T.Asin(sinPitch);
						var pitchSign = sinPitch >= T.Zero
							? T.One
							: -T.One;
						var yaw = cosPitch > gimbalTolerance
							? T.Atan2
								(
									matrix.ZAxis.X,
									matrix.ZAxis.Z
								)
							: T.Atan2
								(
									pitchSign * matrix.YAxis.X,
									matrix.XAxis.X
								);
						var roll = cosPitch > gimbalTolerance
							? T.Atan2
								(
									matrix.XAxis.Y,
									matrix.YAxis.Y
								)
							: T.Zero;
						return Rotation.Of
							(
								x: Angle.FromRadians(pitch),
								y: Angle.FromRadians(yaw),
								z: Angle.FromRadians(roll)
							);
					}
			}
	}