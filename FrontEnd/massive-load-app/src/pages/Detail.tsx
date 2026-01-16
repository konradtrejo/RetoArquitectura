import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { uploadService } from '../core/service/uploadService';
import type { UploadDetail } from '../core/Interface/UploadDetail';

export const DetailPage = () => {
  const { id } = useParams<{ id: string }>();
  const [detail, setDetail] = useState<UploadDetail | null>(null);

  useEffect(() => {
    if (id) {
      uploadService.getDetail(id).then(res => setDetail(res.data));
    }
  }, [id]);

  if (!detail) return <p className="p-6">Cargando detalles...</p>;

  const progress = (detail.processedRows / detail.totalRows) * 100;

  return (
    <div className="p-6 max-w-4xl mx-auto">
      <h2 className="text-2xl font-bold mb-6">Detalle de Carga: {detail.fileName}</h2>
      
      <div className="bg-white shadow rounded-lg p-6 mb-6">
        <div className="flex justify-between mb-2">
          <span className="text-sm font-medium text-blue-700">Progreso de procesamiento</span>
          <span className="text-sm font-medium text-blue-700">{progress.toFixed(0)}%</span>
        </div>
        
        {/* Barra de progreso */}
        <div className="w-full bg-gray-200 rounded-full h-4 mb-4">
          <div 
            className="bg-blue-600 h-4 rounded-full transition-all duration-500" 
            style={{ width: `${progress}%` }}
          ></div>
        </div>

        <div className="grid grid-cols-2 gap-4 mt-4">
          <div className="p-4 bg-gray-50 rounded">
            <p className="text-gray-500 text-sm">Total de filas</p>
            <p className="text-xl font-bold">{detail.totalRows}</p>
          </div>
          <div className="p-4 bg-gray-50 rounded">
            <p className="text-gray-500 text-sm">Procesadas con éxito</p>
            <p className="text-xl font-bold text-green-600">{detail.processedRows}</p>
          </div>
        </div>
      </div>


      {detail.errors && detail.errors.length > 0 && (
        <div className="bg-red-50 border-l-4 border-red-400 p-4">
          <h3 className="text-red-800 font-bold mb-2">Errores encontrados:</h3>
          <ul className="list-disc ml-5 text-red-700">
            {detail.errors.map((error, index) => (
              <li key={index}>{error}</li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
};