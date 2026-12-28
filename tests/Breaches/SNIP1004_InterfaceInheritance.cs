namespace Breaches.SNIP1004_InterfaceInheritance;

public interface IPosts { string[] Titles(); }

public interface IArchive : IPosts { string[] Archived(); }
