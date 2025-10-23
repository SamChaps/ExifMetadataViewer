# EXIF Metadata Viewer

A WinUI 3 desktop application for viewing, comparing, and analyzing EXIF metadata in JPEG and PNG images.

## Features

- **View Metadata**: Display comprehensive EXIF, TIFF, GPS, and XMP metadata with human-readable names (250+ properties)
- **Resize Images**: Scale images and compare metadata before/after
- **EXIF Rotation**: Rotate images using EXIF orientation tags (no pixel manipulation)
- **Compare Images**: Side-by-side metadata comparison of two images with difference reporting

## Requirements

- Windows 10/11 (version 1809 or later)
- .NET 8.0 SDK
- Windows App SDK

## Building

```bash
git clone <your-repo-url>
cd ExifMetadataViewer
dotnet build
dotnet run
```

Or open `ExifMetadataViewer.sln` in Visual Studio 2022.

## Usage

1. **View Image Metadata**: Select an image to view all its metadata
2. **Resize Image**: Resize to 800x600 and compare metadata preservation
3. **EXIF Rotate**: Rotate orientation tag (cycles through 0°, 90°, 180°, 270°)
4. **Compare Metadata**: Select two images to compare their metadata

The app displays results in three columns: Original/First image, Modified/Second image, and Differences.

## Supported Metadata

- EXIF (camera settings, exposure, ISO, lens info)
- TIFF (dimensions, resolution, compression)
- GPS (location, altitude, direction)
- XMP (Dublin Core, Photoshop, Camera Raw, ratings)

## Technical Notes

- Uses `BitmapEncoder.CreateForTranscodingAsync()` to preserve metadata during operations
- JFIF header changes during re-encoding are normal
- EXIF orientation values: 1=Normal, 6=90°CW, 3=180°, 8=270°CW

