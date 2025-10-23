using System.Collections.Generic;

namespace ExifMetadataViewer;

public static class ExifMetadataComparer
{
    public static List<string> CompareMetadata(
        Dictionary<string, string> originalMetadata,
        Dictionary<string, string> modifiedMetadata)
    {
        var differences = new List<string>();
        int removedCount = 0;
        int changedCount = 0;
        int addedCount = 0;

        // Find properties that exist in original but not in modified
        foreach (var kvp in originalMetadata)
        {
            if (!modifiedMetadata.ContainsKey(kvp.Key))
            {
                removedCount++;
                differences.Add($"❌ Removed: {kvp.Key}");
                differences.Add($"   Original: {kvp.Value}");
                differences.Add("");
            }
            else if (modifiedMetadata[kvp.Key] != kvp.Value)
            {
                changedCount++;
                differences.Add($"⚠️ Changed: {kvp.Key}");
                differences.Add($"   Original: {kvp.Value}");
                differences.Add($"   Modified: {modifiedMetadata[kvp.Key]}");
                differences.Add("");
            }
        }

        // Find properties that exist in modified but not in original
        foreach (var kvp in modifiedMetadata)
        {
            if (!originalMetadata.ContainsKey(kvp.Key))
            {
                addedCount++;
                differences.Add($"➕ Added: {kvp.Key}");
                differences.Add($"   Value: {kvp.Value}");
                differences.Add("");
            }
        }

        if (differences.Count == 0)
        {
            differences.Add("✅ No differences found - metadata preserved perfectly!");
        }
        else
        {
            // Add summary at the beginning
            var summary = new List<string>
            {
                "📊 Summary:",
                $"   {changedCount} property(ies) changed",
                $"   {removedCount} property(ies) removed",
                $"   {addedCount} property(ies) added",
                "",
                "ℹ️ Note: JFIF header changes (Density, Version) are normal",
                "when re-encoding JPEG images.",
                "",
                "═══════════════════════════════════════",
                ""
            };
            differences.InsertRange(0, summary);
        }

        return differences;
    }
}
