namespace ExifMetadataViewer;

public class DifferenceItem
{
    public string PropertyPath { get; set; } = "";
    public string FriendlyName { get; set; } = "";
    public string ChangeType { get; set; } = ""; // "Changed", "Removed", "Added"
    public string OriginalValue { get; set; } = "";
    public string ModifiedValue { get; set; } = "";
}
