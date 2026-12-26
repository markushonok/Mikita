namespace Sample;

public interface IItem {}

public interface IItemList
	: System.Collections.Generic.IEnumerable<IItem> {}