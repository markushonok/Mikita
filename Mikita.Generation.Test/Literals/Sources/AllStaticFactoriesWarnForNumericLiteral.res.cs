using Mikita.Measurement.Angles;
using Mikita.Measurement.Lengths;
using Mikita.Measurement.Masses;
using Mikita.Measurement.Temperatures;

static class Sample
	{
		static void Read()
			{
				var a = Angle.FromRadians(1.0);
				var b = Angle.FromDegrees(1.0);
				var c = Angle.FromTurns(1.0);
				var d = Length.FromKilometers(1.0);
				var e = Length.FromMeters(1.0);
				var f = Length.FromCentimeters(1.0);
				var g = Length.FromMillimeters(1.0);
				var h = Mass.FromTonnes(1.0);
				var i = Mass.FromKilograms(1.0);
				var j = Mass.FromGrams(1.0);
				var k = Temperature.FromKelvins(1.0);
				var l = Temperature.FromCelsius(1.0);
				var m = Temperature.FromFahrenheit(1.0);
			}
	}