using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.Demo.PdfToImage.Definitions;

/// <summary>
/// Essential parameters.
/// </summary>
public class Input
{
    /// <summary>
    /// Path to the input PDF file.
    /// </summary>
    /// <example>C:\files\document.pdf</example>
    [DisplayFormat(DataFormatString = "Text")]
    [DefaultValue("")]
    public string InputFilePath { get; set; }

    /// <summary>
    /// Path where the output PNG file will be saved.
    /// </summary>
    /// <example>C:\files\document.png</example>
    [DisplayFormat(DataFormatString = "Text")]
    [DefaultValue("")]
    public string OutputFilePath { get; set; }
}
