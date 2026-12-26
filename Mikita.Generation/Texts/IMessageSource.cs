namespace Mikita.Generation.Texts;

public interface IMessageSource
	{
		string TextWith
			(
				string path,
				string key
			);
	}