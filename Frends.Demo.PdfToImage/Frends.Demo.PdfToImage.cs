using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using Frends.Demo.PdfToImage.Definitions;
using Frends.Demo.PdfToImage.Helpers;
using PDFtoImage;
using SkiaSharp;

namespace Frends.Demo.PdfToImage;

/// <summary>
/// Task Class for Demo operations.
/// </summary>
public static class Demo
{
    /// <summary>
    /// Convert a pdf to png file
    /// [Documentation](https://tasks.frends.com/tasks/frends-tasks/Frends-Demo-PdfToImage)
    /// </summary>
    /// <param name="input">Essential parameters.</param>
    /// <param name="options">Additional parameters.</param>
    /// <param name="cancellationToken">A cancellation token provided by Frends Platform.</param>
    /// <returns>object { bool Success, string OutputFilePath, object Error { string Message, Exception AdditionalInfo } }</returns>
    public static Result PdfToImage(
        [PropertyTab] Input input,
        [PropertyTab] Options options,
        CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(input.InputFilePath))
                throw new ArgumentException("Input file path must not be empty.");

            if (string.IsNullOrWhiteSpace(input.OutputFilePath))
                throw new ArgumentException("Output file path must not be empty.");

            if (!File.Exists(input.InputFilePath))
                throw new FileNotFoundException($"Input file not found: {input.InputFilePath}");

            if (File.Exists(input.OutputFilePath) && !options.OverwriteExistingFile)
                throw new IOException($"Output file already exists: {input.OutputFilePath}");

            var outputDirectory = Path.GetDirectoryName(input.OutputFilePath);
            if (!string.IsNullOrEmpty(outputDirectory) && !Directory.Exists(outputDirectory))
                Directory.CreateDirectory(outputDirectory);

            using var pdfStream = File.OpenRead(input.InputFilePath);
            var pages = Conversion.ToImages(pdfStream).ToList();

            cancellationToken.ThrowIfCancellationRequested();

            SaveCombinedPng(pages, input.OutputFilePath);

            return new Result
            {
                Success = true,
                OutputFilePath = input.OutputFilePath,
                Error = null,
            };
        }
        catch (Exception ex)
        {
            return ErrorHandler.Handle(ex, options.ThrowErrorOnFailure, options.ErrorMessageOnFailure);
        }
    }

    private static void SaveCombinedPng(List<SKBitmap> pages, string outputFilePath)
    {
        var totalHeight = pages.Sum(p => p.Height);
        var maxWidth = pages.Max(p => p.Width);

        using var combined = new SKBitmap(maxWidth, totalHeight);
        using var canvas = new SKCanvas(combined);
        canvas.Clear(SKColors.White);

        var y = 0;
        foreach (var page in pages)
        {
            canvas.DrawBitmap(page, 0, y);
            y += page.Height;
            page.Dispose();
        }

        using var image = SKImage.FromBitmap(combined);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var outputStream = File.OpenWrite(outputFilePath);
        data.SaveTo(outputStream);
    }
}
