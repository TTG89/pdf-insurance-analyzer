using Microsoft.AspNetCore.Mvc;
using PdfInsuranceAnalyzer.Models;

namespace PdfInsuranceAnalyzer.Controllers
{
    /// <summary>
    /// Controller that handles all document-related HTTP requests
    /// [ApiController] tells ASP.NET this is an API controller (not a web page controller)
    /// [Route] defines the base URL path for all endpoints in this controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        /// <summary>
        /// Configuration settings from appsettings.json
        /// IConfiguration is dependency injection - ASP.NET automatically provides this
        /// </summary>
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Logger for debugging and monitoring
        /// Dependency injection again - ASP.NET provides this automatically
        /// </summary>
        private readonly ILogger<DocumentsController> _logger;

        /// <summary>
        /// Constructor - runs when the controller is created
        /// ASP.NET automatically injects the dependencies we need
        /// </summary>
        public DocumentsController(IConfiguration configuration, ILogger<DocumentsController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// HTTP POST endpoint for uploading files
        /// [HttpPost] means this responds to POST requests
        /// The route will be: POST /api/documents/upload
        /// </summary>
        [HttpPost("upload")]
        public async Task<ActionResult<ApiResponse<Document>>> UploadDocument(IFormFile file)
        {
            try
            {
                // Log that we received an upload request (helpful for debugging)
                _logger.LogInformation("Received file upload request");

                // Step 1: Validate that a file was actually sent
                if (file == null || file.Length == 0)
                {
                    _logger.LogWarning("No file provided in upload request");
                    return BadRequest(ApiResponse<Document>.ErrorResponse(
                        "No file provided", 
                        "Please select a file to upload"));
                }

                // Step 2: Validate file type (must be PDF)
                if (file.ContentType != "application/pdf")
                {
                    _logger.LogWarning($"Invalid file type: {file.ContentType}");
                    return BadRequest(ApiResponse<Document>.ErrorResponse(
                        $"Invalid file type: {file.ContentType}", 
                        "Only PDF files are allowed"));
                }

                // Step 3: Check file size (get limit from configuration)
                var maxFileSizeBytes = _configuration.GetValue<long>("FileUpload:MaxFileSizeBytes", 52428800); // 50MB default
                if (file.Length > maxFileSizeBytes)
                {
                    _logger.LogWarning($"File too large: {file.Length} bytes (max: {maxFileSizeBytes})");
                    return BadRequest(ApiResponse<Document>.ErrorResponse(
                        $"File size ({file.Length:N0} bytes) exceeds maximum allowed size ({maxFileSizeBytes:N0} bytes)",
                        "File is too large"));
                }

                // Step 4: Create a new Document object to track this file
                var document = new Document
                {
                    FileName = file.FileName,
                    FileSizeBytes = file.Length,
                    ContentType = file.ContentType,
                    Status = DocumentStatus.Uploaded
                };

                // Step 5: Create a unique directory for this file
                // We use the document ID to create a unique folder
                var uploadPath = _configuration.GetValue<string>("FileUpload:UploadPath", "wwwroot/uploads");
                var documentDirectory = Path.Combine(uploadPath, document.Id.ToString());
                
                // Create the directory if it doesn't exist
                Directory.CreateDirectory(documentDirectory);

                // Step 6: Save the file to disk
                var filePath = Path.Combine(documentDirectory, file.FileName);
                document.FilePath = filePath;

                // Use a FileStream to save the uploaded file
                // 'using' ensures the file is properly closed when done
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation($"File saved successfully: {filePath}");

                // Step 7: Return success response with document info
                return Ok(ApiResponse<Document>.SuccessResponse(
                    document, 
                    "File uploaded successfully"));
            }
            catch (Exception ex)
            {
                // If anything goes wrong, log the error and return a 500 error
                _logger.LogError(ex, "Error occurred during file upload");
                return StatusCode(500, ApiResponse<Document>.ErrorResponse(
                    ex.Message, 
                    "An error occurred while uploading the file"));
            }
        }
    }
}