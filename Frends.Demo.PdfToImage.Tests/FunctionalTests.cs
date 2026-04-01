using System;
using System.IO;
using System.Threading;
using Frends.Demo.PdfToImage.Definitions;
using NUnit.Framework;
using SkiaSharp;

namespace Frends.Demo.PdfToImage.Tests;

[TestFixture]
public class FunctionalTests : TestBase
{
    private const int RealPdfPageCount = 16;

    [Test]
    public void ShouldConvertRealPdfToSinglePng()
    {
        Assume.That(File.Exists(RealPdfPath), "Test PDF not found — place test.pdf in TestFiles/");
        var outputPath = Path.Combine(TempDirectory, "output.png");

        var result = Demo.PdfToImage(
            new Input { InputFilePath = RealPdfPath, OutputFilePath = outputPath },
            new Options { ThrowErrorOnFailure = true },
            CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(result.OutputFilePath, Is.EqualTo(outputPath));
        Assert.That(File.Exists(outputPath), Is.True);
        Assert.That(new FileInfo(outputPath).Length, Is.GreaterThan(0));
    }

    [Test]
    public void ShouldStitchAllRealPdfPagesVertically()
    {
        Assume.That(File.Exists(RealPdfPath), "Test PDF not found — place test.pdf in TestFiles/");
        var singlePageOutput = Path.Combine(TempDirectory, "single.png");
        Demo.PdfToImage(
            new Input { InputFilePath = CreateTestPdf(1, "single.pdf"), OutputFilePath = singlePageOutput },
            new Options { ThrowErrorOnFailure = true },
            CancellationToken.None);

        var realPdfOutput = Path.Combine(TempDirectory, "real.png");
        Demo.PdfToImage(
            new Input { InputFilePath = RealPdfPath, OutputFilePath = realPdfOutput },
            new Options { ThrowErrorOnFailure = true },
            CancellationToken.None);

        using var realImage = SKBitmap.Decode(realPdfOutput);

        Assert.That(realImage.Height, Is.GreaterThan(realImage.Width));
    }

    [Test]
    public void ShouldConvert10PagePdfToSinglePng()
    {
        const int pageCount = 10;
        var inputPath = CreateTestPdf(pageCount, "ten-pages.pdf");
        var outputPath = Path.Combine(TempDirectory, "ten-pages.png");

        var result = Demo.PdfToImage(
            new Input { InputFilePath = inputPath, OutputFilePath = outputPath },
            new Options { ThrowErrorOnFailure = true },
            CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(File.Exists(outputPath), Is.True);

        var singlePageOutput = Path.Combine(TempDirectory, "single-ref.png");
        Demo.PdfToImage(
            new Input { InputFilePath = CreateTestPdf(1, "single-ref.pdf"), OutputFilePath = singlePageOutput },
            new Options { ThrowErrorOnFailure = true },
            CancellationToken.None);

        using var tenPageImage = SKBitmap.Decode(outputPath);
        using var singlePageImage = SKBitmap.Decode(singlePageOutput);

        Assert.That(tenPageImage.Height, Is.EqualTo(singlePageImage.Height * pageCount));
        Assert.That(tenPageImage.Width, Is.EqualTo(singlePageImage.Width));
    }

    [Test]
    public void ShouldOverwriteExistingFile()
    {
        Assume.That(File.Exists(RealPdfPath), "Test PDF not found — place test.pdf in TestFiles/");
        var outputPath = Path.Combine(TempDirectory, "output.png");
        File.WriteAllText(outputPath, "old content");

        var result = Demo.PdfToImage(
            new Input { InputFilePath = RealPdfPath, OutputFilePath = outputPath },
            new Options { OverwriteExistingFile = true, ThrowErrorOnFailure = true },
            CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(new FileInfo(outputPath).Length, Is.GreaterThan("old content".Length));
    }

    [Test]
    public void ShouldThrowWhenOutputFileExistsAndOverwriteIsFalse()
    {
        Assume.That(File.Exists(RealPdfPath), "Test PDF not found — place test.pdf in TestFiles/");
        var outputPath = Path.Combine(TempDirectory, "output.png");
        File.WriteAllText(outputPath, "old content");

        Assert.Throws<Exception>(() =>
            Demo.PdfToImage(
                new Input { InputFilePath = RealPdfPath, OutputFilePath = outputPath },
                new Options { OverwriteExistingFile = false, ThrowErrorOnFailure = true },
                CancellationToken.None));
    }

    [Test]
    public void ShouldCreateOutputDirectoryIfMissing()
    {
        Assume.That(File.Exists(RealPdfPath), "Test PDF not found — place test.pdf in TestFiles/");
        var outputPath = Path.Combine(TempDirectory, "subdir", "nested", "output.png");

        var result = Demo.PdfToImage(
            new Input { InputFilePath = RealPdfPath, OutputFilePath = outputPath },
            new Options { ThrowErrorOnFailure = true },
            CancellationToken.None);

        Assert.That(result.Success, Is.True);
        Assert.That(File.Exists(outputPath), Is.True);
    }
}
