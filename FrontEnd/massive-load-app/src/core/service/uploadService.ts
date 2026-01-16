import api from './axiosInstance';
import type { LoginRes } from '../Interface/LoginRes';
import type {UploadHistory} from '../Interface/UploadHistory'
import type {UploadDetail} from '../Interface/UploadDetail'
import type { LoginReq } from '../Interface/LoginReq';

export const uploadService = {
  login: (data: LoginReq) => api.post<LoginRes>('/auth/login', data),
  
  uploadExcel: (file: File) => {
    const formData = new FormData();
    formData.append('file', file);
    return api.post('/control/upload', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  getHistory: () => api.get<UploadHistory[]>('/uploads/history'),
  
  getDetail: (id: string) => api.get<UploadDetail>(`/uploads/${id}`)
};