using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Streams;

namespace ExifMetadataViewer;

public sealed partial class MainWindow : Window
{
    private Dictionary<string, string> _originalMetadataDict = new();
    private Dictionary<string, string> _resultMetadataDict = new();
    private List<MetadataItem> _originalMetadataList = new();
    private List<MetadataItem> _resultMetadataList = new();
    private string _originalFileType = "";
    private string _resultFileType = "";

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnViewMetadataClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;

        try
        {
            var storageFile = await PickImageFileAsync(button);
            if (storageFile == null)
            {
                StatusText.Text = "No file selected.";
                return;
            }

            var (decoder, inputStream) = await LoadImageAsync(storageFile);
            using (inputStream)
            {
                _originalFileType = GetCodecName(decoder.DecoderInformation.CodecId);
                await ReadAndDisplayMetadataAsync(decoder, OriginalMetadataList, _originalMetadataDict, _originalMetadataList);
            }

            // Clear the other columns
            _resultMetadataList.Clear();
            ResultMetadataList.ItemsSource = null;
            DifferencesMetadataList.ItemsSource = null;
            _resultMetadataDict.Clear();
            _resultFileType = "";
            
            UpdateColumnHeaders();

            StatusText.Text = $"Viewing metadata for: {storageFile.Name}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void OnResizeImageClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;

        try
        {
            var storageFile = await PickImageFileAsync(button);
            if (storageFile == null)
            {
                StatusText.Text = "No file selected.";
                return;
            }

            var (decoder, inputStream) = await LoadImageAsync(storageFile);
            using (inputStream)
            {
                _originalFileType = GetCodecName(decoder.DecoderInformation.CodecId);
                var originalMetadata = await decoder.BitmapProperties.GetPropertiesAsync(new List<string>());
                await DisplayMetadataAsync(originalMetadata, OriginalMetadataList, _originalMetadataDict, _originalMetadataList);

                // Create output file and encode
                var outputFile = await CreateOutputFileAsync(storageFile, "resized_output.jpg");
                using var outputStream = await outputFile.OpenAsync(FileAccessMode.ReadWrite);

                var encoder = await BitmapEncoder.CreateForTranscodingAsync(outputStream, decoder);
                encoder.BitmapTransform.ScaledWidth = 800;
                encoder.BitmapTransform.ScaledHeight = 600;
                await encoder.FlushAsync();

                // Read metadata from resized image
                var (resizedDecoder, resizedStream) = await LoadImageAsync(outputFile);
                using (resizedStream)
                {
                    _resultFileType = GetCodecName(resizedDecoder.DecoderInformation.CodecId);
                    await ReadAndDisplayMetadataAsync(resizedDecoder, ResultMetadataList, _resultMetadataDict, _resultMetadataList);
                }

                UpdateColumnHeaders();
                DisplayDifferences();
                StatusText.Text = $"Resized image saved to: {outputFile.Path}";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void OnRotateImageClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;

        try
        {
            var storageFile = await PickImageFileAsync(button);
            if (storageFile == null)
            {
                StatusText.Text = "No file selected.";
                return;
            }

            ushort currentOrientation = 1;
            var (decoder, inputStream) = await LoadImageAsync(storageFile);
            using (inputStream)
            {
                _originalFileType = GetCodecName(decoder.DecoderInformation.CodecId);
                var originalMetadata = await decoder.BitmapProperties.GetPropertiesAsync(new List<string>());
                await DisplayMetadataAsync(originalMetadata, OriginalMetadataList, _originalMetadataDict, _originalMetadataList);

                // Get current orientation
                try
                {
                    var orientationProp = await decoder.BitmapProperties.GetPropertiesAsync(
                        new List<string> { "/app1/ifd/{ushort=274}" });
                    if (orientationProp.TryGetValue("/app1/ifd/{ushort=274}", out var orientationValue))
                    {
                        currentOrientation = (ushort)orientationValue.Value;
                    }
                }
                catch { /* No orientation tag, use default */ }

                // Calculate next orientation (rotate 90° clockwise)
                // EXIF orientation values: 1=Normal, 6=Rotate90CW, 3=Rotate180, 8=Rotate270CW
                ushort newOrientation = currentOrientation switch
                {
                    1 => 6,  // Normal -> Rotate 90° CW
                    6 => 3,  // 90° CW -> 180°
                    3 => 8,  // 180° -> 270° CW (90° CCW)
                    8 => 1,  // 270° CW -> Normal
                    _ => 6   // Default to 90° CW
                };

                // Create output file and encode
                var outputFile = await CreateOutputFileAsync(storageFile, "exif_rotated_output.jpg");
                using var outputStream = await outputFile.OpenAsync(FileAccessMode.ReadWrite);

                var encoder = await BitmapEncoder.CreateForTranscodingAsync(outputStream, decoder);

                // Update ONLY the orientation EXIF tag
                await encoder.BitmapProperties.SetPropertiesAsync(new[]
                {
                    new KeyValuePair<string, BitmapTypedValue>(
                        "/app1/ifd/{ushort=274}",
                        new BitmapTypedValue(newOrientation, Windows.Foundation.PropertyType.UInt16))
                });

                await encoder.FlushAsync();

                // Read metadata from rotated image
                var (rotatedDecoder, rotatedStream) = await LoadImageAsync(outputFile);
                using (rotatedStream)
                {
                    _resultFileType = GetCodecName(rotatedDecoder.DecoderInformation.CodecId);
                    await ReadAndDisplayMetadataAsync(rotatedDecoder, ResultMetadataList, _resultMetadataDict, _resultMetadataList);
                }

                UpdateColumnHeaders();

                DisplayDifferences();
                StatusText.Text = $"EXIF rotated image saved to: {outputFile.Path} (Orientation: {currentOrientation} → {newOrientation})";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void OnCompareMetadataClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;

        try
        {
            // Pick first image
            var storageFile1 = await PickImageFileAsync(button, "Select the first image...");
            if (storageFile1 == null)
            {
                StatusText.Text = "No first image selected.";
                return;
            }

            // Pick second image
            var storageFile2 = await PickImageFileAsync(button, $"First image selected: {storageFile1.Path}. Now select the second image...");
            if (storageFile2 == null)
            {
                StatusText.Text = "No second image selected.";
                return;
            }

            // Read first image metadata
            var (decoder1, inputStream1) = await LoadImageAsync(storageFile1);
            using (inputStream1)
            {
                _originalFileType = GetCodecName(decoder1.DecoderInformation.CodecId);
                await ReadAndDisplayMetadataAsync(decoder1, OriginalMetadataList, _originalMetadataDict, _originalMetadataList);
            }

            // Read second image metadata
            var (decoder2, inputStream2) = await LoadImageAsync(storageFile2);
            using (inputStream2)
            {
                _resultFileType = GetCodecName(decoder2.DecoderInformation.CodecId);
                await ReadAndDisplayMetadataAsync(decoder2, ResultMetadataList, _resultMetadataDict, _resultMetadataList);
            }

            UpdateColumnHeaders();
            DisplayDifferences();
            StatusText.Text = $"Comparing: {storageFile1.Path} vs {storageFile2.Path}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private void DisplayDifferences()
    {
        var (differences, summary) = ExifMetadataComparer.CompareMetadata(_originalMetadataDict, _resultMetadataDict);
        DifferencesMetadataList.ItemsSource = differences;
        DifferencesSummary.Text = summary;
    }

    private void OnCopyOriginalClick(object sender, RoutedEventArgs e)
    {
        CopyMetadataToClipboard(_originalMetadataList);
    }

    private void OnCopyResultClick(object sender, RoutedEventArgs e)
    {
        CopyMetadataToClipboard(_resultMetadataList);
    }

    private void OnCopyDifferencesClick(object sender, RoutedEventArgs e)
    {
        var (differences, summary) = ExifMetadataComparer.CompareMetadata(_originalMetadataDict, _resultMetadataDict);
        CopyDifferencesToClipboard(differences, summary);
    }

    private void CopyMetadataToClipboard(List<MetadataItem> items)
    {
        if (items == null || !items.Any())
        {
            StatusText.Text = "No metadata to copy.";
            return;
        }

        var lines = items.Select(item => 
        {
            if (string.IsNullOrEmpty(item.FriendlyName))
                return $"{item.PropertyPath}: {item.Value}";
            else
                return $"{item.PropertyPath} ({item.FriendlyName}): {item.Value}";
        });
        
        var text = string.Join(Environment.NewLine, lines);
        
        var dataPackage = new DataPackage();
        dataPackage.SetText(text);
        Clipboard.SetContent(dataPackage);
        
        StatusText.Text = $"Copied {items.Count} properties to clipboard.";
    }
    
    private void CopyDifferencesToClipboard(List<DifferenceItem> differences, string summary)
    {
        if (differences == null || !differences.Any())
        {
            StatusText.Text = "No differences to copy.";
            return;
        }

        var lines = new List<string> { summary, "" };
        
        foreach (var diff in differences)
        {
            var line = $"{diff.ChangeType}: {diff.PropertyPath}";
            if (!string.IsNullOrEmpty(diff.FriendlyName) && diff.FriendlyName != diff.PropertyPath)
            {
                line += $" ({diff.FriendlyName})";
            }
            lines.Add(line);
            
            if (!string.IsNullOrEmpty(diff.OriginalValue))
            {
                lines.Add($"   Original: {diff.OriginalValue}");
            }
            if (!string.IsNullOrEmpty(diff.ModifiedValue))
            {
                lines.Add($"   Modified: {diff.ModifiedValue}");
            }
            lines.Add("");
        }
        
        var text = string.Join(Environment.NewLine, lines);
        
        var dataPackage = new DataPackage();
        dataPackage.SetText(text);
        Clipboard.SetContent(dataPackage);
        
        StatusText.Text = $"Copied {differences.Count} differences to clipboard.";
    }

    private async Task<StorageFile?> PickImageFileAsync(Button button, string? promptMessage = null)
    {
        if (promptMessage != null)
        {
            StatusText.Text = promptMessage;
        }

        var picker = new FileOpenPicker(button.XamlRoot.ContentIslandEnvironment.AppWindowId);
        picker.ViewMode = PickerViewMode.Thumbnail;
        picker.SuggestedStartLocation = PickerLocationId.PicturesLibrary;
        picker.FileTypeFilter.Add(".jpg");
        picker.FileTypeFilter.Add(".jpeg");
        picker.FileTypeFilter.Add(".png");

        var imageFile = await picker.PickSingleFileAsync();
        if (imageFile == null) return null;
        
        return await StorageFile.GetFileFromPathAsync(imageFile.Path);
    }

    private static async Task<(BitmapDecoder decoder, IRandomAccessStream stream)> LoadImageAsync(StorageFile file)
    {
        var stream = await file.OpenAsync(FileAccessMode.Read);
        var decoder = await BitmapDecoder.CreateAsync(stream);
        return (decoder, stream);
    }

    private static async Task ReadAndDisplayMetadataAsync(
        BitmapDecoder decoder, 
        ListView targetList, 
        Dictionary<string, string> metadataDict,
        List<MetadataItem> metadataList)
    {
        var metadata = await decoder.BitmapProperties.GetPropertiesAsync(new List<string>());
        await DisplayMetadataAsync(metadata, targetList, metadataDict, metadataList);
    }

    private static async Task DisplayMetadataAsync(
        BitmapPropertySet metadata,
        ListView targetList,
        Dictionary<string, string> metadataDict,
        List<MetadataItem> metadataList)
    {
        var (displayItems, dict) = await ExifMetadataReader.ReadMetadataAsync(metadata);
        
        metadataDict.Clear();
        foreach (var kvp in dict)
        {
            metadataDict[kvp.Key] = kvp.Value;
        }
        
        metadataList.Clear();
        metadataList.AddRange(displayItems);
        
        targetList.ItemsSource = displayItems;
    }

    private static async Task<StorageFile> CreateOutputFileAsync(StorageFile sourceFile, string outputFileName)
    {
        var parent = await sourceFile.GetParentAsync();
        return await parent.CreateFileAsync(outputFileName, CreationCollisionOption.ReplaceExisting);
    }

    private static string GetCodecName(Guid codecId)
    {
        if (codecId == BitmapDecoder.JpegDecoderId) return "JPEG";
        if (codecId == BitmapDecoder.PngDecoderId) return "PNG";
        if (codecId == BitmapDecoder.BmpDecoderId) return "BMP";
        if (codecId == BitmapDecoder.GifDecoderId) return "GIF";
        if (codecId == BitmapDecoder.TiffDecoderId) return "TIFF";
        if (codecId == BitmapDecoder.JpegXRDecoderId) return "JPEG XR";
        if (codecId == BitmapDecoder.IcoDecoderId) return "ICO";
        if (codecId == BitmapDecoder.HeifDecoderId) return "HEIF";
        if (codecId == BitmapDecoder.WebpDecoderId) return "WebP";
        return "Unknown";
    }

    private void UpdateColumnHeaders()
    {
        LeftColumnHeader.Text = string.IsNullOrEmpty(_originalFileType) 
            ? "First Image / Original:" 
            : $"First Image / Original: ({_originalFileType})";
        
        RightColumnHeader.Text = string.IsNullOrEmpty(_resultFileType) 
            ? "Second Image / Result:" 
            : $"Second Image / Result: ({_resultFileType})";
    }
}
