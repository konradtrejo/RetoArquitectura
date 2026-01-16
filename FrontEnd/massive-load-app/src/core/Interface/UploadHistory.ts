export interface UploadHistory {
  id: string;
  date: string;
  status: 'Pending' | 'Processing' | 'Completed' | 'Failed';
  fileName: string;
}