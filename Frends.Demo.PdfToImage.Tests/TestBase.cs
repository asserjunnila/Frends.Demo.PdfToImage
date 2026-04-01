using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;

namespace Frends.Demo.PdfToImage.Tests;

public abstract class TestBase : IDisposable
{
    protected TestBase()
    {
        TempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(TempDirectory);
    }

    protected string TempDirectory { get; }

    protected static string RealPdfPath =>
        Path.Combine(TestContext.CurrentContext.TestDirectory, "TestFiles", "test.pdf");

    public void Dispose()
    {
        if (Directory.Exists(TempDirectory))
            Directory.Delete(TempDirectory, recursive: true);
    }

    /// <summary>
    /// Creates a minimal valid PDF with the given number of blank 100x100 pages.
    /// </summary>
    protected string CreateTestPdf(int pageCount = 1, string fileName = null)
    {
        fileName ??= $"test-{pageCount}page.pdf";
        var path = Path.Combine(TempDirectory, fileName);

        var kidsRef = string.Join(" ", Enumerable.Range(3, pageCount).Select(i => $"{i} 0 R"));
        var obj1 = "1 0 obj\n<</Type/Catalog/Pages 2 0 R>>\nendobj\n";
        var obj2 = $"2 0 obj\n<</Type/Pages/Kids[{kidsRef}]/Count {pageCount}>>\nendobj\n";
        var pageObjs = Enumerable.Range(3, pageCount)
            .Select(i => $"{i} 0 obj\n<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]>>\nendobj\n")
            .ToArray();

        var objectCount = 2 + pageCount;
        var offsets = new long[objectCount + 1];

        var pos = 9L; // "%PDF-1.4\n"
        offsets[1] = pos;
        pos += obj1.Length;
        offsets[2] = pos;
        pos += obj2.Length;
        for (var i = 0; i < pageCount; i++)
        {
            offsets[3 + i] = pos;
            pos += pageObjs[i].Length;
        }

        var xrefOffset = pos;

        var sb = new StringBuilder();
        sb.Append("%PDF-1.4\n");
        sb.Append(obj1);
        sb.Append(obj2);
        foreach (var pageObj in pageObjs)
            sb.Append(pageObj);

        sb.Append("xref\n");
        sb.Append($"0 {objectCount + 1}\n");
        sb.Append("0000000000 65535 f \n");
        for (var i = 1; i <= objectCount; i++)
            sb.Append($"{offsets[i]:D10} 00000 n \n");

        sb.Append("trailer\n");
        sb.Append($"<</Size {objectCount + 1}/Root 1 0 R>>\n");
        sb.Append("startxref\n");
        sb.Append($"{xrefOffset}\n");
        sb.Append("%%EOF");

        File.WriteAllBytes(path, Encoding.ASCII.GetBytes(sb.ToString()));
        return path;
    }
}
