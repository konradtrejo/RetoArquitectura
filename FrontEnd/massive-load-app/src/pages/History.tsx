import { useEffect, useState } from 'react';
import { uploadService } from '../core/service/uploadService';
import  type { UploadHistory } from '../core/Interface/UploadHistory';
import { Link } from 'react-router-dom';

export const HistoryPage = () => {
  const [history, setHistory] = useState<UploadHistory[]>([]);

  useEffect(() => {
    uploadService.getHistory().then(res => setHistory(res.data));
  }, []);

  return (
    <div className="p-6">
      <h2 className="text-2xl font-bold mb-4">Historial de Cargas</h2>
      <table className="min-w-full bg-white border">
        <thead>
          <tr>
            <th className="border p-2 text-left">ID</th>
            <th className="border p-2 text-left">Fecha</th>
            <th className="border p-2 text-left">Estado</th>
            <th className="border p-2 text-left">Acción</th>
          </tr>
        </thead>
        <tbody>
          {history.map(item => (
            <tr key={item.id}>
              <td className="border p-2">{item.id}</td>
              <td className="border p-2">{item.date}</td>
              <td className="border p-2">
                <span className={`px-2 py-1 rounded text-sm ${item.status === 'Completed' ? 'bg-green-100' : 'bg-yellow-100'}`}>
                  {item.status}
                </span>
              </td>
              <td className="border p-2 text-blue-500">
                <Link to={`/detail/${item.id}`}>Ver Detalle</Link>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};