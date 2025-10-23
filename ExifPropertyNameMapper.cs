using System.Collections.Generic;

namespace ExifMetadataViewer;

public static class ExifPropertyNameMapper
{
    private static readonly Dictionary<string, string> PropertyNames = new()
    {
        // System properties
        { "System.Photo.DateTaken", "Date Taken" },
        { "System.Photo.CameraManufacturer", "Camera Manufacturer" },
        { "System.Photo.CameraModel", "Camera Model" },
        { "System.Photo.FNumber", "F-Number (Aperture)" },
        { "System.Photo.ExposureTime", "Exposure Time" },
        { "System.Photo.ISOSpeed", "ISO Speed" },
        { "System.Photo.FocalLength", "Focal Length" },
        { "System.Photo.Flash", "Flash" },
        { "System.Photo.Orientation", "Orientation" },
        { "System.Photo.LensManufacturer", "Lens Manufacturer" },
        { "System.Photo.LensModel", "Lens Model" },
        { "System.Image.HorizontalSize", "Width" },
        { "System.Image.VerticalSize", "Height" },
        { "System.Image.BitDepth", "Bit Depth" },
        
        // GPS properties
        { "System.GPS.Latitude", "GPS Latitude" },
        { "System.GPS.Longitude", "GPS Longitude" },
        { "System.GPS.Altitude", "GPS Altitude" },
        
        // APP0 (JFIF) properties
        { "/app0/{ushort=0}", "JFIF Version" },
        { "/app0/{ushort=1}", "Density Units" },
        { "/app0/{ushort=2}", "X Density" },
        { "/app0/{ushort=3}", "Y Density" },
        { "/app0/{ushort=4}", "Thumbnail Width" },
        { "/app0/{ushort=5}", "Thumbnail Height" },
        { "/app0/{ushort=6}", "Thumbnail Data" },
        
        // EXIF IFD properties (comprehensive list)
        { "/app1/ifd/exif/{ushort=33434}", "Exposure Time" },
        { "/app1/ifd/exif/{ushort=33437}", "F-Number" },
        { "/app1/ifd/exif/{ushort=34850}", "Exposure Program" },
        { "/app1/ifd/exif/{ushort=34852}", "Spectral Sensitivity" },
        { "/app1/ifd/exif/{ushort=34855}", "ISO Speed" },
        { "/app1/ifd/exif/{ushort=34856}", "OECF" },
        { "/app1/ifd/exif/{ushort=34864}", "Sensitivity Type" },
        { "/app1/ifd/exif/{ushort=34865}", "Standard Output Sensitivity" },
        { "/app1/ifd/exif/{ushort=34866}", "Recommended Exposure Index" },
        { "/app1/ifd/exif/{ushort=34867}", "ISO Speed" },
        { "/app1/ifd/exif/{ushort=34868}", "ISO Speed Latitude yyy" },
        { "/app1/ifd/exif/{ushort=34869}", "ISO Speed Latitude zzz" },
        { "/app1/ifd/exif/{ushort=36864}", "EXIF Version" },
        { "/app1/ifd/exif/{ushort=36867}", "Date/Time Original" },
        { "/app1/ifd/exif/{ushort=36868}", "Date/Time Digitized" },
        { "/app1/ifd/exif/{ushort=36880}", "Offset Time" },
        { "/app1/ifd/exif/{ushort=36881}", "Offset Time Original" },
        { "/app1/ifd/exif/{ushort=36882}", "Offset Time Digitized" },
        { "/app1/ifd/exif/{ushort=37121}", "Components Configuration" },
        { "/app1/ifd/exif/{ushort=37122}", "Compressed Bits Per Pixel" },
        { "/app1/ifd/exif/{ushort=37377}", "Shutter Speed Value (APEX)" },
        { "/app1/ifd/exif/{ushort=37378}", "Aperture Value (APEX)" },
        { "/app1/ifd/exif/{ushort=37379}", "Brightness Value" },
        { "/app1/ifd/exif/{ushort=37380}", "Exposure Bias" },
        { "/app1/ifd/exif/{ushort=37381}", "Max Aperture Value" },
        { "/app1/ifd/exif/{ushort=37382}", "Subject Distance" },
        { "/app1/ifd/exif/{ushort=37383}", "Metering Mode" },
        { "/app1/ifd/exif/{ushort=37384}", "Light Source" },
        { "/app1/ifd/exif/{ushort=37385}", "Flash" },
        { "/app1/ifd/exif/{ushort=37386}", "Focal Length" },
        { "/app1/ifd/exif/{ushort=37396}", "Subject Area" },
        { "/app1/ifd/exif/{ushort=37500}", "Maker Note" },
        { "/app1/ifd/exif/{ushort=37510}", "User Comment" },
        { "/app1/ifd/exif/{ushort=37520}", "Subsec Time" },
        { "/app1/ifd/exif/{ushort=37521}", "Subsec Time Original" },
        { "/app1/ifd/exif/{ushort=37522}", "Subsec Time Digitized" },
        { "/app1/ifd/exif/{ushort=40960}", "FlashPix Version" },
        { "/app1/ifd/exif/{ushort=40961}", "Color Space" },
        { "/app1/ifd/exif/{ushort=40962}", "Pixel X Dimension" },
        { "/app1/ifd/exif/{ushort=40963}", "Pixel Y Dimension" },
        { "/app1/ifd/exif/{ushort=40964}", "Related Sound File" },
        { "/app1/ifd/exif/{ushort=41483}", "Flash Energy" },
        { "/app1/ifd/exif/{ushort=41484}", "Spatial Frequency Response" },
        { "/app1/ifd/exif/{ushort=41486}", "Focal Plane X Resolution" },
        { "/app1/ifd/exif/{ushort=41487}", "Focal Plane Y Resolution" },
        { "/app1/ifd/exif/{ushort=41488}", "Focal Plane Resolution Unit" },
        { "/app1/ifd/exif/{ushort=41492}", "Subject Location" },
        { "/app1/ifd/exif/{ushort=41493}", "Exposure Index" },
        { "/app1/ifd/exif/{ushort=41495}", "Sensing Method" },
        { "/app1/ifd/exif/{ushort=41728}", "File Source" },
        { "/app1/ifd/exif/{ushort=41729}", "Scene Type" },
        { "/app1/ifd/exif/{ushort=41730}", "CFA Pattern" },
        { "/app1/ifd/exif/{ushort=41985}", "Custom Rendered" },
        { "/app1/ifd/exif/{ushort=41986}", "Exposure Mode" },
        { "/app1/ifd/exif/{ushort=41987}", "White Balance" },
        { "/app1/ifd/exif/{ushort=41988}", "Digital Zoom Ratio" },
        { "/app1/ifd/exif/{ushort=41989}", "Focal Length In 35mm Film" },
        { "/app1/ifd/exif/{ushort=41990}", "Scene Capture Type" },
        { "/app1/ifd/exif/{ushort=41991}", "Gain Control" },
        { "/app1/ifd/exif/{ushort=41992}", "Contrast" },
        { "/app1/ifd/exif/{ushort=41993}", "Saturation" },
        { "/app1/ifd/exif/{ushort=41994}", "Sharpness" },
        { "/app1/ifd/exif/{ushort=41995}", "Device Settings Description" },
        { "/app1/ifd/exif/{ushort=41996}", "Subject Distance Range" },
        { "/app1/ifd/exif/{ushort=42016}", "Image Unique ID" },
        { "/app1/ifd/exif/{ushort=42032}", "Camera Owner Name" },
        { "/app1/ifd/exif/{ushort=42033}", "Body Serial Number" },
        { "/app1/ifd/exif/{ushort=42034}", "Lens Specification" },
        { "/app1/ifd/exif/{ushort=42035}", "Lens Make" },
        { "/app1/ifd/exif/{ushort=42036}", "Lens Model" },
        { "/app1/ifd/exif/{ushort=42037}", "Lens Serial Number" },
        { "/app1/ifd/exif/{ushort=42240}", "Gamma" },
        
        // IFD (main image) properties - TIFF tags
        { "/app1/ifd/{ushort=254}", "New Subfile Type" },
        { "/app1/ifd/{ushort=255}", "Subfile Type" },
        { "/app1/ifd/{ushort=256}", "Image Width" },
        { "/app1/ifd/{ushort=257}", "Image Height" },
        { "/app1/ifd/{ushort=258}", "Bits Per Sample" },
        { "/app1/ifd/{ushort=259}", "Compression" },
        { "/app1/ifd/{ushort=262}", "Photometric Interpretation" },
        { "/app1/ifd/{ushort=263}", "Thresholding" },
        { "/app1/ifd/{ushort=264}", "Cell Width" },
        { "/app1/ifd/{ushort=265}", "Cell Length" },
        { "/app1/ifd/{ushort=266}", "Fill Order" },
        { "/app1/ifd/{ushort=269}", "Document Name" },
        { "/app1/ifd/{ushort=270}", "Image Description" },
        { "/app1/ifd/{ushort=271}", "Camera Manufacturer" },
        { "/app1/ifd/{ushort=272}", "Camera Model" },
        { "/app1/ifd/{ushort=273}", "Strip Offsets" },
        { "/app1/ifd/{ushort=274}", "Orientation" },
        { "/app1/ifd/{ushort=277}", "Samples Per Pixel" },
        { "/app1/ifd/{ushort=278}", "Rows Per Strip" },
        { "/app1/ifd/{ushort=279}", "Strip Byte Counts" },
        { "/app1/ifd/{ushort=282}", "X Resolution" },
        { "/app1/ifd/{ushort=283}", "Y Resolution" },
        { "/app1/ifd/{ushort=284}", "Planar Configuration" },
        { "/app1/ifd/{ushort=290}", "Gray Response Unit" },
        { "/app1/ifd/{ushort=291}", "Gray Response Curve" },
        { "/app1/ifd/{ushort=296}", "Resolution Unit" },
        { "/app1/ifd/{ushort=301}", "Transfer Function" },
        { "/app1/ifd/{ushort=305}", "Software" },
        { "/app1/ifd/{ushort=306}", "Date/Time" },
        { "/app1/ifd/{ushort=315}", "Artist" },
        { "/app1/ifd/{ushort=316}", "Host Computer" },
        { "/app1/ifd/{ushort=317}", "Predictor" },
        { "/app1/ifd/{ushort=318}", "White Point" },
        { "/app1/ifd/{ushort=319}", "Primary Chromaticities" },
        { "/app1/ifd/{ushort=320}", "Color Map" },
        { "/app1/ifd/{ushort=321}", "Halftone Hints" },
        { "/app1/ifd/{ushort=322}", "Tile Width" },
        { "/app1/ifd/{ushort=323}", "Tile Length" },
        { "/app1/ifd/{ushort=324}", "Tile Offsets" },
        { "/app1/ifd/{ushort=325}", "Tile Byte Counts" },
        { "/app1/ifd/{ushort=330}", "Sub IFDs" },
        { "/app1/ifd/{ushort=332}", "Ink Set" },
        { "/app1/ifd/{ushort=333}", "Ink Names" },
        { "/app1/ifd/{ushort=334}", "Number Of Inks" },
        { "/app1/ifd/{ushort=336}", "Dot Range" },
        { "/app1/ifd/{ushort=337}", "Target Printer" },
        { "/app1/ifd/{ushort=338}", "Extra Samples" },
        { "/app1/ifd/{ushort=339}", "Sample Format" },
        { "/app1/ifd/{ushort=340}", "SMin Sample Value" },
        { "/app1/ifd/{ushort=341}", "SMax Sample Value" },
        { "/app1/ifd/{ushort=342}", "Transfer Range" },
        { "/app1/ifd/{ushort=512}", "JPEG Proc" },
        { "/app1/ifd/{ushort=513}", "JPEG Interchange Format" },
        { "/app1/ifd/{ushort=514}", "JPEG Interchange Format Length" },
        { "/app1/ifd/{ushort=515}", "JPEG Restart Interval" },
        { "/app1/ifd/{ushort=517}", "JPEG Lossless Predictors" },
        { "/app1/ifd/{ushort=518}", "JPEG Point Transforms" },
        { "/app1/ifd/{ushort=519}", "JPEG Q Tables" },
        { "/app1/ifd/{ushort=520}", "JPEG DC Tables" },
        { "/app1/ifd/{ushort=521}", "JPEG AC Tables" },
        { "/app1/ifd/{ushort=529}", "YCbCr Coefficients" },
        { "/app1/ifd/{ushort=530}", "YCbCr Sub Sampling" },
        { "/app1/ifd/{ushort=531}", "YCbCr Positioning" },
        { "/app1/ifd/{ushort=532}", "Reference Black White" },
        { "/app1/ifd/{ushort=18246}", "Rating (Percent)" },
        { "/app1/ifd/{ushort=18249}", "Rating" },
        { "/app1/ifd/{ushort=33432}", "Copyright" },
        { "/app1/ifd/{ushort=33723}", "IPTC/NAA" },
        { "/app1/ifd/{ushort=34377}", "Photoshop Image Resources" },
        { "/app1/ifd/{ushort=50341}", "Print Image Matching" },
        { "/app1/ifd/PaddingSchema:padding", "Padding" },
        
        // Thumbnail IFD properties (IFD1)
        { "/app1/thumbnail/{ushort=259}", "Thumbnail Compression" },
        { "/app1/thumbnail/{ushort=282}", "Thumbnail X Resolution" },
        { "/app1/thumbnail/{ushort=283}", "Thumbnail Y Resolution" },
        { "/app1/thumbnail/{ushort=296}", "Thumbnail Resolution Unit" },
        { "/app1/thumbnail/{ushort=513}", "Thumbnail Offset" },
        { "/app1/thumbnail/{ushort=514}", "Thumbnail Length" },
        { "/app1/thumbnail/{}", "Thumbnail Data" },
        
        // GPS IFD properties
        { "/app1/ifd/gps/{ushort=0}", "GPS Version ID" },
        { "/app1/ifd/gps/{ushort=1}", "GPS Latitude Ref" },
        { "/app1/ifd/gps/{ushort=2}", "GPS Latitude" },
        { "/app1/ifd/gps/{ushort=3}", "GPS Longitude Ref" },
        { "/app1/ifd/gps/{ushort=4}", "GPS Longitude" },
        { "/app1/ifd/gps/{ushort=5}", "GPS Altitude Ref" },
        { "/app1/ifd/gps/{ushort=6}", "GPS Altitude" },
        { "/app1/ifd/gps/{ushort=7}", "GPS Time Stamp" },
        { "/app1/ifd/gps/{ushort=8}", "GPS Satellites" },
        { "/app1/ifd/gps/{ushort=9}", "GPS Status" },
        { "/app1/ifd/gps/{ushort=10}", "GPS Measure Mode" },
        { "/app1/ifd/gps/{ushort=11}", "GPS DOP" },
        { "/app1/ifd/gps/{ushort=12}", "GPS Speed Ref" },
        { "/app1/ifd/gps/{ushort=13}", "GPS Speed" },
        { "/app1/ifd/gps/{ushort=14}", "GPS Track Ref" },
        { "/app1/ifd/gps/{ushort=15}", "GPS Track" },
        { "/app1/ifd/gps/{ushort=16}", "GPS Img Direction Ref" },
        { "/app1/ifd/gps/{ushort=17}", "GPS Img Direction" },
        { "/app1/ifd/gps/{ushort=18}", "GPS Map Datum" },
        { "/app1/ifd/gps/{ushort=19}", "GPS Dest Latitude Ref" },
        { "/app1/ifd/gps/{ushort=20}", "GPS Dest Latitude" },
        { "/app1/ifd/gps/{ushort=21}", "GPS Dest Longitude Ref" },
        { "/app1/ifd/gps/{ushort=22}", "GPS Dest Longitude" },
        { "/app1/ifd/gps/{ushort=23}", "GPS Dest Bearing Ref" },
        { "/app1/ifd/gps/{ushort=24}", "GPS Dest Bearing" },
        { "/app1/ifd/gps/{ushort=25}", "GPS Dest Distance Ref" },
        { "/app1/ifd/gps/{ushort=26}", "GPS Dest Distance" },
        { "/app1/ifd/gps/{ushort=27}", "GPS Processing Method" },
        { "/app1/ifd/gps/{ushort=28}", "GPS Area Information" },
        { "/app1/ifd/gps/{ushort=29}", "GPS Date Stamp" },
        { "/app1/ifd/gps/{ushort=30}", "GPS Differential" },
        { "/app1/ifd/gps/{ushort=31}", "GPS H Positioning Error" },
        
        // Interop IFD properties
        { "/app1/ifd/exif/interop/{ushort=1}", "Interoperability Index" },
        { "/app1/ifd/exif/interop/{ushort=2}", "Interoperability Version" },
        
        // XMP properties
        { "/xmp/dc:creator", "Creator" },
        { "/xmp/dc:title", "Title" },
        { "/xmp/dc:subject", "Subject" },
        { "/xmp/dc:description", "Description" },
        { "/xmp/dc:rights", "Rights" },
        { "/xmp/dc:format", "Format" },
        { "/xmp/dc:contributor", "Contributor" },
        { "/xmp/dc:coverage", "Coverage" },
        { "/xmp/dc:date", "Date" },
        { "/xmp/dc:identifier", "Identifier" },
        { "/xmp/dc:language", "Language" },
        { "/xmp/dc:publisher", "Publisher" },
        { "/xmp/dc:relation", "Relation" },
        { "/xmp/dc:source", "Source" },
        { "/xmp/dc:type", "Type" },
        { "/xmp/xmp:CreateDate", "Create Date" },
        { "/xmp/xmp:ModifyDate", "Modify Date" },
        { "/xmp/xmp:MetadataDate", "Metadata Date" },
        { "/xmp/xmp:CreatorTool", "Creator Tool" },
        { "/xmp/xmp:Rating", "XMP Rating" },
        { "/xmp/xmp:Label", "Label" },
        { "/xmp/xmp:Nickname", "Nickname" },
        { "/xmp/xmpMM:DocumentID", "Document ID" },
        { "/xmp/xmpMM:InstanceID", "Instance ID" },
        { "/xmp/xmpMM:OriginalDocumentID", "Original Document ID" },
        { "/xmp/xmpMM:History", "History" },
        { "/xmp/xmpRights:Marked", "Rights Marked" },
        { "/xmp/xmpRights:WebStatement", "Rights Web Statement" },
        { "/xmp/photoshop:Credit", "Credit" },
        { "/xmp/photoshop:Source", "Source" },
        { "/xmp/photoshop:City", "City" },
        { "/xmp/photoshop:State", "State" },
        { "/xmp/photoshop:Country", "Country" },
        { "/xmp/photoshop:DateCreated", "Date Created" },
        { "/xmp/photoshop:Headline", "Headline" },
        { "/xmp/photoshop:Instructions", "Instructions" },
        { "/xmp/photoshop:TransmissionReference", "Transmission Reference" },
        { "/xmp/photoshop:AuthorsPosition", "Authors Position" },
        { "/xmp/photoshop:CaptionWriter", "Caption Writer" },
        { "/xmp/photoshop:Category", "Category" },
        { "/xmp/MicrosoftPhoto:Rating", "Microsoft Photo Rating" },
        { "/xmp/MicrosoftPhoto:LastKeywordXMP", "Last Keyword XMP" },
        { "/xmp/MicrosoftPhoto:LastKeywordIPTC", "Last Keyword IPTC" },
        { "/xmp/tiff:Make", "Make" },
        { "/xmp/tiff:Model", "Model" },
        { "/xmp/tiff:Orientation", "Orientation" },
        { "/xmp/tiff:XResolution", "X Resolution" },
        { "/xmp/tiff:YResolution", "Y Resolution" },
        { "/xmp/tiff:ResolutionUnit", "Resolution Unit" },
        { "/xmp/tiff:Software", "Software" },
        { "/xmp/tiff:DateTime", "Date Time" },
        { "/xmp/exif:ExposureTime", "Exposure Time" },
        { "/xmp/exif:FNumber", "F Number" },
        { "/xmp/exif:ExposureProgram", "Exposure Program" },
        { "/xmp/exif:ISOSpeedRatings", "ISO Speed Ratings" },
        { "/xmp/exif:DateTimeOriginal", "Date Time Original" },
        { "/xmp/exif:DateTimeDigitized", "Date Time Digitized" },
        { "/xmp/exif:ShutterSpeedValue", "Shutter Speed Value" },
        { "/xmp/exif:ApertureValue", "Aperture Value" },
        { "/xmp/exif:ExposureBiasValue", "Exposure Bias Value" },
        { "/xmp/exif:MaxApertureValue", "Max Aperture Value" },
        { "/xmp/exif:MeteringMode", "Metering Mode" },
        { "/xmp/exif:Flash", "Flash" },
        { "/xmp/exif:FocalLength", "Focal Length" },
        { "/xmp/exif:UserComment", "User Comment" },
        { "/xmp/exif:ColorSpace", "Color Space" },
        { "/xmp/exif:PixelXDimension", "Pixel X Dimension" },
        { "/xmp/exif:PixelYDimension", "Pixel Y Dimension" },
        { "/xmp/exif:FocalPlaneXResolution", "Focal Plane X Resolution" },
        { "/xmp/exif:FocalPlaneYResolution", "Focal Plane Y Resolution" },
        { "/xmp/exif:FocalPlaneResolutionUnit", "Focal Plane Resolution Unit" },
        { "/xmp/exif:ExposureMode", "Exposure Mode" },
        { "/xmp/exif:WhiteBalance", "White Balance" },
        { "/xmp/exif:FocalLengthIn35mmFilm", "Focal Length In 35mm Film" },
        { "/xmp/exif:SceneCaptureType", "Scene Capture Type" },
        { "/xmp/exif:LensModel", "Lens Model" },
        { "/xmp/exif:LensMake", "Lens Make" },
        { "/xmp/aux:Lens", "Lens" },
        { "/xmp/aux:LensInfo", "Lens Info" },
        { "/xmp/aux:SerialNumber", "Serial Number" },
        { "/xmp/crs:Version", "Camera Raw Version" },
        { "/xmp/crs:WhiteBalance", "White Balance" },
        { "/xmp/crs:Temperature", "Temperature" },
        { "/xmp/crs:Tint", "Tint" },
    };

    public static string GetFriendlyName(string propertyPath)
    {
        return PropertyNames.TryGetValue(propertyPath, out var friendlyName) ? friendlyName : propertyPath;
    }

    public static string NormalizePath(string path)
    {
        // Replace /app1/{ushort=0}/ with /app1/ifd/ (main image IFD)
        if (path.Contains("/app1/{ushort=0}/"))
        {
            path = path.Replace("/app1/{ushort=0}/", "/app1/ifd/");
        }
        
        // Replace /app1/{ushort=1}/ with /app1/thumbnail/ (thumbnail IFD)
        if (path.Contains("/app1/{ushort=1}/"))
        {
            path = path.Replace("/app1/{ushort=1}/", "/app1/thumbnail/");
        }
        
        // Handle the EXIF and GPS sub-IFDs
        path = path.Replace("/{ushort=34665}/", "/exif/");
        path = path.Replace("/{ushort=34853}/", "/gps/");
        path = path.Replace("/{ushort=40965}/", "/interop/");
        
        // Clean up double slashes
        path = path.Replace("/app1/ifd//gps/", "/app1/ifd/gps/");
        path = path.Replace("/app1/ifd//exif/", "/app1/ifd/exif/");
        path = path.Replace("/exif//interop/", "/exif/interop/");
        
        while (path.Contains("//"))
        {
            path = path.Replace("//", "/");
        }
            
        return path;
    }

    public static bool ShouldSkipProperty(string path)
    {
        return path.Contains("/luminance/") || 
               path.Contains("/chrominance/") ||
               path.Contains("/[1]unknown/") ||
               path.StartsWith("/[1]app0/") ||
               path.StartsWith("/[1]app1/") ||
               (path.Contains("/unknown/") && !path.Contains("ushort")) ||
               path == "/app1/thumbnail/{}";
    }
}
