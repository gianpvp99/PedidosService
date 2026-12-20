import { useEffect, useState } from 'react'
import { eliminarPedido, listarPedidos } from '../services/pedidoService'
import type { Pedido } from '../types/Pedido'
import PedidoForm from '../components/PedidoForm'

interface Props {
  token: string
  onLogout: () => void
}

export default function Pedidos({ token, onLogout }: Props) {
  const [pedidos, setPedidos] = useState<Pedido[]>([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [formulario, setFormulario] = useState<{ pedido?: Pedido } | null>(null)
  const [version, setVersion] = useState(0)
  const [eliminando, setEliminando] = useState<number | null>(null)
  const [aviso, setAviso] = useState('')
  
  async function eliminar(pedido: Pedido) {
    const mensaje = `¿Eliminar el pedido ${pedido.numeroPedido} de ${pedido.cliente}?`

    if (!window.confirm(mensaje)) return

    setEliminando(pedido.id)
    setAviso('')

    try {
        const status = await eliminarPedido(token, pedido.id)

        if (status === 401) return onLogout()

        if (status === 204 || status === 404) {
        setAviso(status === 204
            ? 'Pedido eliminado.'
            : 'El pedido ya no estaba disponible.')

        recargar()
        } else {
        setAviso('No se pudo eliminar el pedido.')
        }
    } catch {
        setAviso('Se perdió la conexión. Actualiza el listado.')
    } finally {
        setEliminando(null)
    }
  }

  function recargar() {
    setError('')
    setCargando(true)
    setVersion(v => v + 1)
  }

  useEffect(() => {
    const controller = new AbortController()

    async function cargarPedidos() {
      try {
        const datos = await listarPedidos(token, controller.signal)

        if (controller.signal.aborted) return

        if (datos === null) {
          onLogout()
          return
        }

        setPedidos(datos)
      } catch {
        if (!controller.signal.aborted) {
          setError('No se pudieron cargar los pedidos')
        }
      } finally {
        if (!controller.signal.aborted) {
          setCargando(false)
        }
      }
    }

    cargarPedidos()

    return () => controller.abort()
  }, [token, onLogout, version])

  return (
    <main className="contenedor">
      <header className="cabecera">
        <h1>Pedidos</h1>

        <div className="acciones">
          <button onClick={() => setFormulario({})}>Nuevo pedido</button>
          <button className="btn-secundario" onClick={onLogout}>Cerrar sesión</button>
        </div>
      </header>

      {formulario && (
        <PedidoForm
          token={token}
          pedido={formulario.pedido}
          onLogout={onLogout}
          onCerrar={() => setFormulario(null)}
          onGuardado={() => {
            setFormulario(null)
            recargar()
          }}
        />
      )}

      {cargando && <p>Cargando pedidos...</p>}
      {aviso && <p role="status">{aviso}</p>}

      {error && (
        <div role="alert">
          <p className="error">{error}</p>
          <button onClick={recargar}>Reintentar</button>
        </div>
      )}

      {!cargando && !error && (
        <div className="tabla">
          <table>
            <thead>
              <tr>
                <th>N° Pedido</th>
                <th>Cliente</th>
                <th>Fecha</th>
                <th>Total</th>
                <th>Estado</th>
                <th>Acciones</th>
              </tr>
            </thead>

            <tbody>
              {pedidos.map(pedido => (
                <tr key={pedido.id}>
                  <td>{pedido.numeroPedido}</td>
                  <td>{pedido.cliente}</td>
                  <td>{pedido.fecha.split('-').reverse().join('/')}</td>
                  <td>{pedido.total.toFixed(2)}</td>
                  <td>
                    <span className="estado">{pedido.estado}</span>
                  </td>
                  <td>
                    <button
                        className="btn-secundario"
                        disabled={eliminando !== null}
                        onClick={() => setFormulario({ pedido })}
                    >
                        Editar
                    </button>

                    <button
                        className="btn-eliminar"
                        disabled={eliminando !== null}
                        onClick={() => eliminar(pedido)}
                    >
                        {eliminando === pedido.id ? 'Eliminando...' : 'Eliminar'}
                    </button>
                    </td>
                </tr>
              ))}

              {pedidos.length === 0 && (
                <tr>
                  <td colSpan={6} className="sin-registros">
                    Aún no hay pedidos registrados.
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      )}
    </main>
  )
}