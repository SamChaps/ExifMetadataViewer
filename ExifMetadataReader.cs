using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;

namespace ExifMetadataViewer;

public static class ExifMetadataReader
{
    public static async Task<(List<MetadataItem> displayItems, Dictionary<string, string> metadataDict)> ReadMetadataAsync(
        BitmapPropertySet metadata)
    {
        var metadataDict = new Dictionary<string, string>();
        var items = new List<MetadataItem>();
        await ExpandMetadataRecursive(metadata, "", items, metadataDict);
        return (items, metadataDict);
    }

    private static async Task ExpandMetadataRecursive(
        BitmapPropertySet metadata, 
        string prefix, 
        List<MetadataItem> items, 
        Dictionary<string, string> metadataDict)
    {
        foreach (var kvp in metadata)
        {
            string currentPath = string.IsNullOrEmpty(prefix) ? kvp.Key : $"{prefix}/{kvp.Key}";
            var value = kvp.Value?.Value;

            if (value is BitmapPropertiesView nestedView)
            {
                try
                {
                    // Recursively expand nested properties
                    var nestedProps = await nestedView.GetPropertiesAsync(new List<string>());
                    
                    // Normalize path for IFD containers
                    string normalizedPath = ExifPropertyNameMapper.NormalizePath(currentPath);
                    await ExpandMetadataRecursive(nestedProps, normalizedPath, items, metadataDict);
                }
                catch (Exception ex)
                {
                    string normalizedPath = ExifPropertyNameMapper.NormalizePath(currentPath);
                    string friendlyName = ExifPropertyNameMapper.GetFriendlyName(normalizedPath);
                    items.Add(new MetadataItem
                    {
                        PropertyPath = normalizedPath,
                        FriendlyName = friendlyName,
                        Value = $"[Failed to expand] - {ex.Message}"
                    });
                }
            }
            else
            {
                string normalizedPath = ExifPropertyNameMapper.NormalizePath(currentPath);
                string friendlyName = ExifPropertyNameMapper.GetFriendlyName(normalizedPath);
                string formattedValue = ExifValueFormatter.FormatPropertyValue(kvp.Value);
                
                // Skip certain technical metadata that's not useful
                if (!ExifPropertyNameMapper.ShouldSkipProperty(normalizedPath))
                {
                    items.Add(new MetadataItem
                    {
                        PropertyPath = normalizedPath,
                        FriendlyName = friendlyName == normalizedPath ? "" : friendlyName,
                        Value = formattedValue
                    });
                    
                    // Store with raw path as key for comparisons
                    metadataDict[normalizedPath] = formattedValue;
                }
            }
        }
    }
}
