import { useState, type SubmitEvent } from 'react'
import { iniciarSesion } from '../services/authService'

interface Props {
  onLogin: (token: string) => void
}

export default function Login({ onLogin }: Props) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [cargando, setCargando] = useState(false)

  async function ingresar(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault()

    setError('')
    setCargando(true)

    try {
      const sesion = await iniciarSesion(email, password)
      onLogin(sesion.token)
    } catch (error) {
      setError(error instanceof Error ? error.message : 'Error al ingresar')
    } finally {
      setCargando(false)
    }
  }

  return (
    <main className="login">
      <form onSubmit={ingresar}>
        <h1>Gestión de pedidos</h1>
        <p>Ingresa tus credenciales para continuar</p>

        <label htmlFor="email">Correo electrónico</label>
        <input
          id="email"
          type="email"
          value={email}
          onChange={e => setEmail(e.target.value)}
          autoComplete="username"
          required
        />

        <label htmlFor="password">Contraseña</label>
        <input
          id="password"
          type="password"
          value={password}
          onChange={e => setPassword(e.target.value)}
          autoComplete="current-password"
          required
        />

        {error && <span className="error" role="alert">{error}</span>}

        <button disabled={cargando}>
          {cargando ? 'Ingresando...' : 'Iniciar sesión'}
        </button>
      </form>
    </main>
  )
}