import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { LoginPage } from './pages/Login';
import { HistoryPage } from './pages/History';
import { DetailPage } from './pages/Detail';
import { Layout } from './components/Layout';
import { ProtectedRoute } from './components/ProtectedRoute'; // Importa el portero

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginPage />} />

 
        <Route element={<ProtectedRoute />}>
          <Route element={<Layout />}>
            <Route path="/history" element={<HistoryPage />} />
            <Route path="/status" element={<DetailPage />} />
            <Route path="/" element={<Navigate to="/history" replace />} />
          </Route>
        </Route>

        <Route path="*" element={<Navigate to="/login" replace />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;