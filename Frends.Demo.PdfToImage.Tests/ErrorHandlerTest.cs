using System;
using System.IO;
using System.Threading;
using Frends.Demo.PdfToImage.Definitions;
using NUnit.Framework;

namespace Frends.Demo.PdfToImage.Tests;

[TestFixture]
public class ErrorHandlerTest : TestBase
{
    private const string CustomErrorMessage = "CustomErrorMessage";

    [Test]
    public void Should_Throw_When_InputFile_Not_Found()
    {
        var ex = Assert.Throws<Exception>(() =>
            Demo.PdfToImage(
                new Input { InputFilePath = "/nonexistent/file.pdf", OutputFilePath = Path.Combine(TempDirectory, "out.png") },
                DefaultOptions(),
                CancellationToken.None));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Does.Contain("not found").IgnoreCase);
    }

    [Test]
    public void Should_Return_Failed_Result_When_ThrowErrorOnFailure_Is_False()
    {
        var options = DefaultOptions();
        options.ThrowErrorOnFailure = false;

        var result = Demo.PdfToImage(
            new Input { InputFilePath = "/nonexistent/file.pdf", OutputFilePath = Path.Combine(TempDirectory, "out.png") },
            options,
            CancellationToken.None);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error, Is.Not.Null);
    }

    [Test]
    public void Should_Use_Custom_ErrorMessageOnFailure()
    {
        var options = DefaultOptions();
        options.ErrorMessageOnFailure = CustomErrorMessage;

        var ex = Assert.Throws<Exception>(() =>
            Demo.PdfToImage(
                new Input { InputFilePath = "/nonexistent/file.pdf", OutputFilePath = Path.Combine(TempDirectory, "out.png") },
                options,
                CancellationToken.None));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Message, Contains.Substring(CustomErrorMessage));
    }

    [Test]
    public void Should_Throw_When_InputFilePath_Is_Empty()
    {
        var ex = Assert.Throws<Exception>(() =>
            Demo.PdfToImage(
                new Input { InputFilePath = string.Empty, OutputFilePath = Path.Combine(TempDirectory, "out.png") },
                DefaultOptions(),
                CancellationToken.None));

        Assert.That(ex, Is.Not.Null);
    }

    private static Options DefaultOptions() => new()
    {
        ThrowErrorOnFailure = true,
        ErrorMessageOnFailure = string.Empty,
    };
}
