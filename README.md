# PDF Insurance Analyzer

A web application for analyzing insurance-related PDF documents using AI to extract insights and provide intelligent suggestions.

## Project Structure

```
pdf-insurance-analyzer/
├── backend/                 # .NET 8 Web API
│   ├── Controllers/         # API controllers
│   ├── Services/           # Business logic services
│   ├── Models/             # Data models
│   ├── Middleware/         # Custom middleware
│   ├── wwwroot/uploads/    # File storage
│   ├── Program.cs          # Application entry point
│   └── PdfInsuranceAnalyzer.csproj
├── frontend/               # React TypeScript application
│   ├── src/
│   │   ├── components/     # React components
│   │   ├── services/       # API services
│   │   ├── hooks/          # Custom React hooks
│   │   ├── types/          # TypeScript type definitions
│   │   ├── utils/          # Utility functions
│   │   ├── App.tsx         # Main App component
│   │   └── main.tsx        # Application entry point
│   ├── public/             # Static assets
│   ├── package.json
│   └── vite.config.ts
└── README.md
```

## Technology Stack

### Backend

- .NET 8 Web API
- PdfPig for PDF text extraction
- Entity Framework Core (In-Memory for development)
- Swagger for API documentation

### Frontend

- React 18 with TypeScript
- Vite for development server
- Tailwind CSS for styling
- Axios for HTTP requests
- React Query for state management
- React Hook Form for form handling

## Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm

### Backend Setup

1. Navigate to the backend directory:

   ```bash
   cd backend
   ```

2. Restore NuGet packages:

   ```bash
   dotnet restore
   ```

3. Run the API:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:7001` and `http://localhost:5000`.

### Frontend Setup

1. Navigate to the frontend directory:

   ```bash
   cd frontend
   ```

2. Install dependencies:

   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm run dev
   ```

The frontend will be available at `http://localhost:3000`.

## Development

### Code Formatting

- Backend: Use Visual Studio or VS Code with C# extension
- Frontend: ESLint and Prettier are configured
  ```bash
  npm run lint        # Check for linting errors
  npm run lint:fix    # Fix linting errors
  npm run format      # Format code with Prettier
  ```

### API Documentation

When running the backend in development mode, Swagger UI is available at:
`https://localhost:7001/swagger`

## Features (Planned)

- [ ] PDF document upload with drag-and-drop
- [ ] Text extraction from PDF files
- [ ] AI-powered content analysis
- [ ] Intelligent suggestions categorization
- [ ] Multi-document support and comparison
- [ ] Responsive web interface
- [ ] Document management and organization

## Contributing

This project follows standard .NET and React development practices. Please ensure code is properly formatted and tested before submitting changes.
