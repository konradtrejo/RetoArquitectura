import { useState } from 'react';
import { uploadService } from '../core/service/uploadService';
export const UploadPage = ({ onSuccess }: { onSuccess: () => void }) => {
  const [file, setFile] = useState<File | null>(null);

  const handleUpload = async () => {
    // Lógica de axios aquí...
    try {
      if(file){
        await uploadService.uploadExcel(file);
        alert('Archivo cargado con éxito');
      }
    } catch (error) {
      console.error('Error al subir', error);
    }
   // console.log("Subiendo:", file?.name);
    onSuccess(); 
  };

  return (
    <div className="space-y-4">
      <div className="border-2 border-dashed border-gray-300 rounded-xl p-8 text-center hover:border-blue-400 transition-colors">
        <input 
          type="file" 
          accept=".xlsx, .xls" 
          onChange={(e) => setFile(e.target.files?.[0] || null)}
          className="hidden" 
          id="excel-upload"
        />
        <label htmlFor="excel-upload" className="cursor-pointer">
          <svg xmlns="http://www.w3.org/2000/svg" className="mx-auto h-12 w-12 text-gray-400 mb-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M7 16a4 4 0 01-.88-7.903A5 5 0 1115.9 6L16 6a5 5 0 011 9.9M15 13l-3-3m0 0l-3 3m3-3v12" />
          </svg>
          <span className="text-blue-600 font-semibold">Haz clic para subir</span> o arrastra y suelta
        </label>
        {file && <p className="mt-2 text-sm text-green-600 font-medium">{file.name}</p>}
      </div>
      <button 
        onClick={handleUpload}
        disabled={!file}
        className="w-full bg-blue-600 text-white py-3 rounded-xl font-bold disabled:bg-gray-300"
      >
        Procesar Excel
      </button>
    </div>
  );
};