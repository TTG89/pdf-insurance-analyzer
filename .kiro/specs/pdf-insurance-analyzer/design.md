# Design Document - PDF Insurance Analyzer

## Overview

The PDF Insurance Analyzer is a full-stack web application built with React frontend and .NET backend. The system processes insurance-related PDF documents using AI to extract insights and provide intelligent suggestions. The architecture emphasizes learning-friendly code structure, modern web development practices, and scalable design patterns.

## Architecture

### High-Level Architecture

```mermaid
graph TB
    A[React Frontend] --> B[.NET Web API]
    B --> C[PDF Processing Service]
    B --> D[AI Analysis Service]
    C --> E[File Storage]
    D --> F[AI Provider API]

    subgraph "Frontend Layer"
        A
    end

    subgraph "Backend Layer"
        B
        C
        D
    end

    subgraph "External Services"
        E
        F
    end
```

### Technology Stack

**Frontend:**

- React 18 with TypeScript
- Axios for HTTP client (simpler than Apollo for this use case)
- Tailwind CSS for styling
- React Hook Form for form handling
- React Query for state management and caching

**Backend:**

- .NET 8 Web API
- Entity Framework Core (for future database integration)
- ITextSharp or PdfPig for PDF text extraction
- OpenAI API or Azure Cognitive Services for AI analysis

**Development Tools:**

- Vite for React development server
- Hot reload for both frontend and backend
- ESLint and Prettier for code formatting

## Components and Interfaces

### Frontend Components

#### 1. App Component

- Main application shell
- Routing setup
- Global state management

#### 2. FileUpload Component

```typescript
interface FileUploadProps {
  onFilesSelected: (files: File[]) => void;
  maxFileSize: number;
  acceptedTypes: string[];
}
```

#### 3. DocumentList Component

```typescript
interface Document {
  id: string;
  name: string;
  size: number;
  uploadDate: Date;
  status: "uploading" | "processing" | "completed" | "error";
}

interface DocumentListProps {
  documents: Document[];
  onDocumentSelect: (id: string) => void;
}
```

#### 4. AnalysisResults Component

```typescript
interface Suggestion {
  id: string;
  category: "underwriting" | "coverage" | "compliance" | "general";
  title: string;
  description: string;
  confidence: number;
  relevantSection: string;
}

interface AnalysisResultsProps {
  suggestions: Suggestion[];
  extractedText: string;
  documentName: string;
}
```

### Backend API Endpoints

#### Document Management

```csharp
[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> UploadDocument(IFormFile file)

    [HttpGet]
    public async Task<IActionResult> GetDocuments()

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDocument(string id)

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDocument(string id)
}
```

#### Analysis Endpoints

```csharp
[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    [HttpPost("{documentId}/analyze")]
    public async Task<IActionResult> AnalyzeDocument(string documentId)

    [HttpGet("{documentId}/suggestions")]
    public async Task<IActionResult> GetSuggestions(string documentId)
}
```

## Data Models

### Document Model

```csharp
public class DocumentModel
{
    public string Id { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public long FileSize { get; set; }
    public DateTime UploadDate { get; set; }
    public DocumentStatus Status { get; set; }
    public string? ExtractedText { get; set; }
    public List<SuggestionModel> Suggestions { get; set; } = new();
}

public enum DocumentStatus
{
    Uploading,
    Processing,
    Completed,
    Error
}
```

### Suggestion Model

```csharp
public class SuggestionModel
{
    public string Id { get; set; }
    public string DocumentId { get; set; }
    public SuggestionCategory Category { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public double Confidence { get; set; }
    public string RelevantSection { get; set; }
    public DateTime CreatedAt { get; set; }
}

public enum SuggestionCategory
{
    Underwriting,
    Coverage,
    Compliance,
    General
}
```

## Services Architecture

### PDF Processing Service

```csharp
public interface IPdfProcessingService
{
    Task<string> ExtractTextAsync(string filePath);
    Task<DocumentMetadata> GetMetadataAsync(string filePath);
}

public class PdfProcessingService : IPdfProcessingService
{
    // Implementation using PdfPig or iTextSharp
}
```

### AI Analysis Service

```csharp
public interface IAiAnalysisService
{
    Task<List<SuggestionModel>> AnalyzeTextAsync(string text, string documentType);
    Task<string> SummarizeContentAsync(string text);
}

public class OpenAiAnalysisService : IAiAnalysisService
{
    // Implementation using OpenAI API
}
```

## Error Handling

### Frontend Error Handling

- Global error boundary for React components
- Axios interceptors for API error handling
- User-friendly error messages with retry options
- Loading states and progress indicators

### Backend Error Handling

- Global exception middleware
- Structured logging with Serilog
- Proper HTTP status codes
- Detailed error responses for development, sanitized for production

### Error Response Model

```csharp
public class ApiErrorResponse
{
    public string Message { get; set; }
    public string? Details { get; set; }
    public string ErrorCode { get; set; }
    public DateTime Timestamp { get; set; }
}
```

## File Storage Strategy

### Local Development

- Store uploaded files in `wwwroot/uploads` directory
- Organize by date: `/uploads/2024/11/18/`
- Generate unique filenames to prevent conflicts

### Future Considerations

- Azure Blob Storage or AWS S3 for production
- File cleanup policies
- Backup and recovery strategies

## Security Considerations

### File Upload Security

- File type validation (PDF only)
- File size limits (50MB max)
- Virus scanning (future enhancement)
- Secure file naming to prevent path traversal

### API Security

- CORS configuration for frontend domain
- Rate limiting on upload endpoints
- Input validation and sanitization
- Future: Authentication and authorization

## Performance Optimization

### Frontend

- Lazy loading of components
- React Query for caching API responses
- Debounced search and filtering
- Virtual scrolling for large document lists

### Backend

- Async/await patterns throughout
- Background processing for PDF analysis
- Response compression
- Future: Caching with Redis

## Testing Strategy

### Frontend Testing

- Jest and React Testing Library for unit tests
- Component testing with user interactions
- Mock API responses for isolated testing
- E2E testing with Playwright (optional)

### Backend Testing

- xUnit for unit tests
- Integration tests for API endpoints
- Mock external services (AI APIs)
- Test data builders for complex models

### Test Coverage Goals

- Minimum 70% code coverage
- Focus on critical business logic
- Test error scenarios and edge cases

## Development Workflow

### Project Structure

```
pdf-insurance-analyzer/
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   ├── services/
│   │   ├── hooks/
│   │   ├── types/
│   │   └── utils/
│   ├── public/
│   └── package.json
├── backend/
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   ├── Middleware/
│   └── Program.cs
└── README.md
```

### Learning Approach

- Start with basic file upload functionality
- Add PDF text extraction
- Implement simple AI analysis
- Enhance UI progressively
- Add advanced features incrementally

This design provides a solid foundation for building your PDF analyzer while keeping the code educational and maintainable. Each component is designed to be understandable and extensible as you learn and grow the application.
