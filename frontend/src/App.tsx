import { BrowserRouter, Route, Routes } from 'react-router';
import './App.css';
import { LoginPage } from './Routes/LoginPage';
import { ProtectedRoute } from './Routes/ProtectedRoute';
import { RoomsPage } from './Routes/RoomsPage';
import { RoomPage } from './Routes/RoomPage';
import { MainPage } from './Routes/MainPage';
import { RegisterPage } from './Routes/RegisterPage';
import { BookingsPage } from './Routes/BookingsPage';
import { AdminPage } from './Routes/AdminPage';
import { Navbar } from './components/Navbar';

function App() {
  return (
    <BrowserRouter>
      <Navbar />
      <Routes>
        <Route path='/' element={<MainPage />} />
        <Route path='/login' element={<LoginPage />} />
        <Route path='/register' element={<RegisterPage />} />
        <Route element={<ProtectedRoute />}>
          <Route path='/rooms' element={<RoomsPage />} />
          <Route path='/rooms/:roomId' element={<RoomPage />} />
          <Route path='/bookings' element={<BookingsPage />} />
          <Route path='/admin' element={<AdminPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
