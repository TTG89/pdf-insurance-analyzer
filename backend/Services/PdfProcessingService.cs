using PdfInsuranceAnalyzer.Models;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using System.Text;

namespace PdfInsuranceAnalyzer.Services
{
    /// <summary>
    /// Service that handles Pdf text extraction and processing
    /// </summary>
    public class PdfProcessingService : IPdfProcessingService
    {
        /// <summary>
        /// Logger for debugging and monitoring
        /// </summary>
        private readonly ILogger<PdfProcessingService> _logger;

        /// <summary>
        /// Constructor - ASAP.net will automatically inject the logger
        /// </summary>
        public PdfProcessingService(ILogger<PdfProcessingService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Validate that that a file is a readable PDF
        /// </summary>
        Public async Task<bool> ValidatePdfAsync(string filePath)
        {
            try
            {
                
            }
        }
    }
}
