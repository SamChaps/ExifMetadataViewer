using System;
using System.Collections.Generic;
using Windows.Graphics.Imaging;

namespace ExifMetadataViewer;

public static class ExifValueFormatter
{
    public static string FormatPropertyValue(BitmapTypedValue? typedValue)
    {
        if (typedValue?.Value == null)
            return "null";

        var value = typedValue.Value;
        var type = typedValue.Type;

        // Format specific types
        if (value is byte[] byteArray)
        {
            return $"[{byteArray.Length} bytes]";
        }
        else if (type == Windows.Foundation.PropertyType.UInt32Array && value is uint[] uintArray)
        {
            return FormatUIntArray(uintArray);
        }
        else if (type == Windows.Foundation.PropertyType.UInt64Array && value is ulong[] ulongArray)
        {
            return FormatULongArray(ulongArray);
        }
        else if (value is ulong ulongValue)
        {
            return FormatRationalULong(ulongValue);
        }
        else if (value is uint || value is ushort || value is byte || value is int || value is short)
        {
            return value.ToString() ?? "null";
        }

        return value.ToString() ?? "null";
    }

    private static string FormatUIntArray(uint[] uintArray)
    {
        // Handle rational numbers (numerator/denominator pairs)
        if (uintArray.Length == 2 && uintArray[1] != 0)
        {
            double result = (double)uintArray[0] / uintArray[1];
            return $"{result:F4}";
        }
        else if (uintArray.Length % 2 == 0)
        {
            // Multiple rational numbers
            var results = new List<string>();
            for (int i = 0; i + 1 < uintArray.Length; i += 2)
            {
                if (uintArray[i + 1] != 0)
                {
                    double result = (double)uintArray[i] / uintArray[i + 1];
                    results.Add($"{result:F4}");
                }
            }
            return results.Count > 0 ? string.Join(", ", results) : string.Join(", ", uintArray);
        }
        return string.Join(", ", uintArray);
    }

    private static string FormatULongArray(ulong[] ulongArray)
    {
        // Handle multiple rational numbers encoded as ulongs
        var results = new List<string>();
        foreach (var ulongValue in ulongArray)
        {
            uint numerator = (uint)(ulongValue >> 32);
            uint denominator = (uint)(ulongValue & 0xFFFFFFFF);
            
            if (denominator != 0 && denominator != 0xFFFFFFFF)
            {
                double result = (double)numerator / denominator;
                results.Add($"{result:F4}");
            }
            else
            {
                results.Add(ulongValue.ToString());
            }
        }
        return string.Join(", ", results);
    }

    private static string FormatRationalULong(ulong ulongValue)
    {
        // Many EXIF rational values are encoded as single 64-bit values
        // where high 32 bits = numerator, low 32 bits = denominator
        
        uint numerator = (uint)(ulongValue >> 32);
        uint denominator = (uint)(ulongValue & 0xFFFFFFFF);
        
        // If denominator is reasonable (not 0 or max value), treat as rational
        if (denominator > 0 && denominator < 1000000 && numerator < 1000000000)
        {
            double result = (double)numerator / denominator;
            return $"{result:F4}";
        }
        
        return ulongValue.ToString();
    }
}
