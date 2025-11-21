import axios from 'axios';
import { Document, ApiResponse } from '../types/Document';

const api = axios.create({
  baseURL: 'https://localhost:5000/api',
  timeout: 30000, // 30 second timeout for file uploads
});

export const uploadDocument = async (
  file: File
): Promise<ApiResponse<Document>> => {
  const formData = new FormData();
  formData.append('file', file);

  try {
    const response = await api.post<ApiResponse<Document>>(
      '/documents/upload',
      formData,
      {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      }
    );

    return response.data;
  } catch (error) {
    if (axios.isAxiosError(error) && error.response) {
      return error.response.data;
    }

    return {
      success: false,
      message: 'Network error occurred',
      error: 'Failed to connect to server',
    };
  }
};
