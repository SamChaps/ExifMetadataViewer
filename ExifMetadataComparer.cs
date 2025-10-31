using System;
using System.Collections.Generic;

namespace ExifMetadataViewer;

public static class ExifMetadataComparer
{
    public static (List<DifferenceItem> items, string summary) CompareMetadata(
        Dictionary<string, string> originalMetadata,
        Dictionary<string, string> modifiedMetadata)
    {
        var differences = new List<DifferenceItem>();
        int removedCount = 0;
        int changedCount = 0;
        int addedCount = 0;

        // Find properties that exist in original but not in modified
        foreach (var kvp in originalMetadata)
        {
            if (!modifiedMetadata.ContainsKey(kvp.Key))
            {
                removedCount++;
                string friendlyName = ExifPropertyNameMapper.GetFriendlyName(kvp.Key);
                differences.Add(new DifferenceItem
                {
                    PropertyPath = kvp.Key,
                    FriendlyName = friendlyName,
                    ChangeType = "❌ Removed",
                    OriginalValue = kvp.Value,
                    ModifiedValue = ""
                });
            }
            else if (modifiedMetadata[kvp.Key] != kvp.Value)
            {
                changedCount++;
                string friendlyName = ExifPropertyNameMapper.GetFriendlyName(kvp.Key);
                differences.Add(new DifferenceItem
                {
                    PropertyPath = kvp.Key,
                    FriendlyName = friendlyName,
                    ChangeType = "⚠️ Changed",
                    OriginalValue = kvp.Value,
                    ModifiedValue = modifiedMetadata[kvp.Key]
                });
            }
        }

        // Find properties that exist in modified but not in original
        foreach (var kvp in modifiedMetadata)
        {
            if (!originalMetadata.ContainsKey(kvp.Key))
            {
                addedCount++;
                string friendlyName = ExifPropertyNameMapper.GetFriendlyName(kvp.Key);
                differences.Add(new DifferenceItem
                {
                    PropertyPath = kvp.Key,
                    FriendlyName = friendlyName,
                    ChangeType = "➕ Added",
                    OriginalValue = "",
                    ModifiedValue = kvp.Value
                });
            }
        }

        string summary;
        if (differences.Count == 0)
        {
            summary = "✅ No differences found - metadata preserved perfectly!";
        }
        else
        {
            // Sort by change type: Removed, Changed, Added
            differences.Sort((a, b) => 
            {
                int order1 = a.ChangeType.Contains("Removed") ? 0 : a.ChangeType.Contains("Changed") ? 1 : 2;
                int order2 = b.ChangeType.Contains("Removed") ? 0 : b.ChangeType.Contains("Changed") ? 1 : 2;
                
                if (order1 != order2)
                    return order1.CompareTo(order2);
                
                // Within same type, sort by property path
                return string.Compare(a.PropertyPath, b.PropertyPath, StringComparison.Ordinal);
            });
            
            summary = $"📊 Summary: {changedCount} changed, {removedCount} removed, {addedCount} added\n" +
                      $"ℹ️ Note: JFIF header changes (Density, Version) are normal";
        }

        return (differences, summary);
    }
}
