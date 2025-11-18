namespace PdfInsuranceAnalyzer.Models
{
    /// <summary>
    /// Represents a document uploaded to the system
    /// This is our data model - it defines what information we store about each PDF
    /// </summary>
    public class Document
    {
        /// <summary>
        /// Unique identifier for the document (Primary Key)
        /// Guid is a globally unique identifier - like a super unique ID number
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Original filename when uploaded (e.g., "insurance-policy.pdf")
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// File size in bytes (helps us validate and display file info)
        /// </summary>
        public long FileSizeBytes { get; set; }

        /// <summary>
        /// MIME type of the file (should be "application/pdf" for PDFs)
        /// MIME type tells us what kind of file this is
        /// </summary>
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// Path where the file is stored on our server
        /// We'll store files in wwwroot/uploads/[guid]/filename.pdf
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// When the document was uploaded
        /// </summary>
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Current processing status of the document
        /// This enum will help us track what's happening with each file
        /// </summary>
        public DocumentStatus Status { get; set; } = DocumentStatus.Uploaded;

        /// <summary>
        /// Text content extracted from the PDF (will be populated later)
        /// </summary>
        public string? ExtractedText { get; set; }
    }

    /// <summary>
    /// Enum to track the processing status of documents
    /// Enums are like a list of predefined options - helps prevent typos!
    /// </summary>
    public enum DocumentStatus
    {
        Uploaded,      // File just uploaded, not processed yet
        Processing,    // Currently extracting text from PDF
        Completed,     // Text extraction finished successfully
        Failed         // Something went wrong during processing
    }
}