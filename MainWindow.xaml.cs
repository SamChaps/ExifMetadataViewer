using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Streams;

namespace ExifMetadataViewer;

public sealed partial class MainWindow : Window
{
    private Dictionary<string, string> _originalMetadataDict = new();
    private Dictionary<string, string> _resizedMetadataDict = new();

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
                await ReadAndDisplayMetadataAsync(decoder, OriginalMetadataList, _originalMetadataDict);
            }

            // Clear the other columns
            ResizedMetadataList.ItemsSource = null;
            DifferencesMetadataList.ItemsSource = null;
            _resizedMetadataDict.Clear();

            StatusText.Text = $"Viewing metadata for: {storageFile.Name}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void OnPickImageClick(object sender, RoutedEventArgs e)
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
                var originalMetadata = await decoder.BitmapProperties.GetPropertiesAsync(new List<string>());
                await DisplayMetadataAsync(originalMetadata, OriginalMetadataList, _originalMetadataDict);

                // Create output file and encode
                var outputFile = await CreateOutputFileAsync(storageFile, "resized_output.jpg");
                using var outputStream = await outputFile.OpenAsync(FileAccessMode.ReadWrite);

                var encoder = await BitmapEncoder.CreateForTranscodingAsync(outputStream, decoder);
                encoder.BitmapTransform.ScaledWidth = 800;
                encoder.BitmapTransform.ScaledHeight = 600;
                await encoder.BitmapProperties.SetPropertiesAsync(originalMetadata);
                await encoder.FlushAsync();

                // Read metadata from resized image
                var (resizedDecoder, resizedStream) = await LoadImageAsync(outputFile);
                using (resizedStream)
                {
                    await ReadAndDisplayMetadataAsync(resizedDecoder, ResizedMetadataList, _resizedMetadataDict);
                }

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
                var originalMetadata = await decoder.BitmapProperties.GetPropertiesAsync(new List<string>());
                await DisplayMetadataAsync(originalMetadata, OriginalMetadataList, _originalMetadataDict);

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
                await encoder.BitmapProperties.SetPropertiesAsync(originalMetadata);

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
                    await ReadAndDisplayMetadataAsync(rotatedDecoder, ResizedMetadataList, _resizedMetadataDict);
                }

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
                await ReadAndDisplayMetadataAsync(decoder1, OriginalMetadataList, _originalMetadataDict);
            }

            // Read second image metadata
            var (decoder2, inputStream2) = await LoadImageAsync(storageFile2);
            using (inputStream2)
            {
                await ReadAndDisplayMetadataAsync(decoder2, ResizedMetadataList, _resizedMetadataDict);
            }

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
        var differences = ExifMetadataComparer.CompareMetadata(_originalMetadataDict, _resizedMetadataDict);
        DifferencesMetadataList.ItemsSource = differences;
    }

    private async Task<StorageFile> PickImageFileAsync(Button button, string promptMessage = null)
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
        return imageFile != null ? await StorageFile.GetFileFromPathAsync(imageFile.Path) : null;
    }

    private static async Task<(BitmapDecoder decoder, IRandomAccessStream stream)> LoadImageAsync(StorageFile file)
    {
        var stream = await file.OpenAsync(FileAccessMode.Read);
        var decoder = await BitmapDecoder.CreateAsync(stream);
        return (decoder, stream);
    }

    private static async Task ReadAndDisplayMetadataAsync(
        BitmapDecoder decoder, 
        ItemsControl targetList, 
        Dictionary<string, string> metadataDict)
    {
        var metadata = await decoder.BitmapProperties.GetPropertiesAsync(new List<string>());
        await DisplayMetadataAsync(metadata, targetList, metadataDict);
    }

    private static async Task DisplayMetadataAsync(
        BitmapPropertySet metadata,
        ItemsControl targetList,
        Dictionary<string, string> metadataDict)
    {
        var (displayItems, dict) = await ExifMetadataReader.ReadMetadataAsync(metadata);
        
        metadataDict.Clear();
        foreach (var kvp in dict)
        {
            metadataDict[kvp.Key] = kvp.Value;
        }
        
        targetList.ItemsSource = displayItems;
    }

    private static async Task<StorageFile> CreateOutputFileAsync(StorageFile sourceFile, string outputFileName)
    {
        var parent = await sourceFile.GetParentAsync();
        return await parent.CreateFileAsync(outputFileName, CreationCollisionOption.ReplaceExisting);
    }
}
