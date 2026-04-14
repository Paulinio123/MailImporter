#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace GIP.Core.Services
{
    /// <summary>
    /// Merges multiple PDF files into one (first file first, then others in order).
    /// </summary>
    public static class PdfMergeHelper
    {
        /// <summary>
        /// Merge PDFs in the given order into a single file. Order: first path = first pages, then second, etc.
        /// </summary>
        /// <param name="sourcePaths">Paths to PDF files (invoice first recommended).</param>
        /// <param name="outputPath">Path for the merged PDF.</param>
        /// <returns>True if merge succeeded.</returns>
        public static bool MergePdfs(IReadOnlyList<string> sourcePaths, string outputPath)
        {
            if (sourcePaths == null || sourcePaths.Count == 0)
                return false;
            if (sourcePaths.Count == 1)
            {
                try
                {
                    File.Copy(sourcePaths[0], outputPath, true);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            using var outputDocument = new PdfDocument();
            foreach (var path in sourcePaths)
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    continue;
                try
                {
                    using var fs = File.OpenRead(path);
                    using var inputDocument = PdfReader.Open(fs, PdfDocumentOpenMode.Import);
                    foreach (PdfPage page in inputDocument.Pages)
                        outputDocument.AddPage(page);
                }
                catch
                {
                    // Skip broken PDFs
                }
            }

            if (outputDocument.Pages.Count == 0)
                return false;

            try
            {
                var dir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);
                using var outStream = File.Create(outputPath);
                outputDocument.Save(outStream, false);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
