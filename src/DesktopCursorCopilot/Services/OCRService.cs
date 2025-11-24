using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage.Streams;

namespace DesktopCursorCopilot.Services;

public class OCRService
{
    public async Task<string> ExtractTextAsync(Bitmap bitmap)
    {
        if (bitmap == null) throw new ArgumentNullException(nameof(bitmap));

        try
        {
            // Convert Bitmap to SoftwareBitmap for Windows OCR
            var softwareBitmap = await ConvertToSoftwareBitmapAsync(bitmap);

            // Get OCR engine
            var ocrEngine = OcrEngine.TryCreateFromUserProfileLanguages();
            if (ocrEngine == null)
            {
                // Fallback to English if user profile languages not available
                ocrEngine = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en"));
                if (ocrEngine == null)
                {
                    return string.Empty;
                }
            }

            // Perform OCR
            var ocrResult = await ocrEngine.RecognizeAsync(softwareBitmap);

            // Extract text from all lines
            var textLines = new System.Collections.Generic.List<string>();
            foreach (var line in ocrResult.Lines)
            {
                var lineText = string.Empty;
                foreach (var word in line.Words)
                {
                    if (!string.IsNullOrWhiteSpace(lineText))
                    {
                        lineText += " ";
                    }
                    lineText += word.Text;
                }
                if (!string.IsNullOrWhiteSpace(lineText))
                {
                    textLines.Add(lineText);
                }
            }

            return string.Join(Environment.NewLine, textLines);
        }
        catch
        {
            // Return empty string if OCR fails
            return string.Empty;
        }
    }

    private async Task<SoftwareBitmap> ConvertToSoftwareBitmapAsync(Bitmap bitmap)
    {
        using var memoryStream = new MemoryStream();
        bitmap.Save(memoryStream, ImageFormat.Png);
        memoryStream.Position = 0;

        var randomAccessStream = memoryStream.AsRandomAccessStream();
        var decoder = await BitmapDecoder.CreateAsync(randomAccessStream);
        return await decoder.GetSoftwareBitmapAsync();
    }
}

