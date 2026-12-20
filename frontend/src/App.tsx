import { useCallback, useState } from 'react'
import { BrowserRouter, Routes, Route, Navigate } from 'react-router'
import Login from './pages/Login'
import Pedidos from './pages/Pedidos'

export default function App() {
  const [token, setToken] = useState(
    () => sessionStorage.getItem('token') ?? ''
  )

  function iniciarSesion(token: string) {
    sessionStorage.setItem('token', token)
    setToken(token)
  }

  const cerrarSesion = useCallback(() => {
    sessionStorage.removeItem('token')
    setToken('')
  }, [])

  return (
    <BrowserRouter>
      <Routes>
        <Route
          path="/login"
          element={
            token
              ? <Navigate to="/pedidos" replace />
              : <Login onLogin={iniciarSesion} />
          }
        />

        <Route
          path="/pedidos"
          element={
            token
              ? <Pedidos token={token} onLogout={cerrarSesion} />
              : <Navigate to="/login" replace />
          }
        />

        <Route
          path="*"
          element={<Navigate to="/pedidos" replace />}
        />
      </Routes>
    </BrowserRouter>
  )
}