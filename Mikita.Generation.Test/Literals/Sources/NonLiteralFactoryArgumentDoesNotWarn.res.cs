using Mikita.Measurement.Angles;
using Mikita.Measurement.Lengths;

static class Sample
	{
		static void Read(double value)
			{
				var angle = Angle.FromRadians(value);
				var meters = Length.FromMeters(value);
				var inches = Length.FromInches(12.0);
			}
	}