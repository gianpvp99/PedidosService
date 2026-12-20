import { useState, type SubmitEvent } from 'react'
import { iniciarSesion } from '../services/authService'
import { ArrowRight, Eye, EyeOff, Package } from 'lucide-react'

interface Props {
  onLogin: (token: string) => void
}

export default function Login({ onLogin }: Props) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [cargando, setCargando] = useState(false)
  const [mostrar, setMostrar] = useState(false)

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
        <div className="marca"><Package /> PedidosService</div>
        <h1>Iniciar sesión</h1>
        <p>Accede a tus pedidos con tu correo y contraseña.</p>

        <label htmlFor="email">Correo electrónico</label>
        <input
          id="email"
          type="email"
          placeholder="nombre@empresa.com"
          value={email}
          onChange={e => setEmail(e.target.value)}
          autoComplete="username"
          required
        />

        <label htmlFor="password">Contraseña</label>
        <div className="clave">
          <input
            id="password"
            type={mostrar ? 'text' : 'password'}
            value={password}
            onChange={e => setPassword(e.target.value)}
            autoComplete="current-password"
            required
          />
          <button type="button" className="icono" onClick={() => setMostrar(!mostrar)}
            aria-label={mostrar ? 'Ocultar contraseña' : 'Mostrar contraseña'}>
            {mostrar ? <EyeOff /> : <Eye />}
          </button>
        </div>

        {error && <span className="error" role="alert">{error}</span>}

        <button type="submit" disabled={cargando}>
          {cargando ? 'Ingresando…' : 'Ingresar'} <ArrowRight />
        </button>
      </form>
    </main>
  )
}
