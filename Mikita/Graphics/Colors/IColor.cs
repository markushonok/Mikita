namespace Mikita.Graphics.Colors;

public interface IColor<out T>
	{
		T Red { get; }

		T Green { get; }

		T Blue { get; }

		T Alpha { get; }
	}