using PdfInsuranceAnalyzer.Models;

namespace PdfInsuranceAnalyzer.Services
{
    /// <summary>
    /// Interface that defines what the PDF processing servcie can do
    /// </summary>
    public interface IPdfProcessingService
    {
        /// <summary>
        /// Extract text content from pdf file
        /// </summary>
        /// <param name="filePath">Path to the PDF file on desk</param>
        /// <returns>Extracted text content, or null if extraction fails</returns>
        Task<string?> ExtractTextAsync(string filePath);

        /// <summary>
        /// Process a document: extract text and update the document model
        /// </summary>
        /// <param name="document">The document to process</param>
        /// <returns>Updated document with extracted text and new status</returns>
        Task<Document> ProcessDocumentAsync (Document document);

        /// <summary>
        /// Validate that a file is readable PDF
        /// </summary>
        /// <param name="filePath">Path to the file to validate</param>
        /// <returns>True if file is a valid PDF, false otherwise</returns>
        Task<bool> ValidatePdfAsync(string filePath);
    }
}