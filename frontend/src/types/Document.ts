export interface Document {
  id: string;
  fileName: string;
  fileSizeBytes: number;
  contentType: string;
  filePath: string;
  uploadedAt: string;
  status: DocumentStatus;
  extractedText?: string;
}

export enum DocumentStatus {
  Uploaded = 0,
  Processing = 1,
  Completed = 2,
  Failed = 3,
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  error?: string;
}
