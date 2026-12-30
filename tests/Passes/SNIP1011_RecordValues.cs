namespace Passes.SNIP1011_RecordValues;

// An interface from a package counts as a value.
public sealed record Upload(string Title, Facts.IFact Checked);
