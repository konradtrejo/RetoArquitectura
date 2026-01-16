import type { UploadHistory } from "./UploadHistory";

export interface UploadDetail extends UploadHistory {
  totalRows: number;
  processedRows: number;
  errors?: string[];
}