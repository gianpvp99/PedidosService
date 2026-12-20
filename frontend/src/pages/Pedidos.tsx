import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { Package, Plus, Search, ListFilter, Pencil, Trash2, LogOut, RefreshCw, PackageOpen } from 'lucide-react'
import { eliminarPedido, listarPedidos } from '../services/pedidoService'
import type { Pedido } from '../types/Pedido'
import PedidoForm from '../components/PedidoForm'

interface Props {
  token: string
  onLogout: () => void
}

function normalizar(texto: string) {
  return texto.trim().toLowerCase().normalize('NFD').replace(/\p{M}/gu, '')
}

const importe = new Intl.NumberFormat('es-PE', {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2
})

export default function Pedidos({ token, onLogout }: Props) {
  const [pedidos, setPedidos] = useState<Pedido[]>([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [formulario, setFormulario] = useState<{ pedido?: Pedido } | null>(null)
  const [version, setVersion] = useState(0)
  const [eliminando, setEliminando] = useState<number | null>(null)
  const [aviso, setAviso] = useState('')
  const [busqueda, setBusqueda] = useState('')
  const [estado, setEstado] = useState('')

  const estados = [...new Set(pedidos.map(p => p.estado))].sort()
  const texto = normalizar(busqueda)
  const visibles = pedidos.filter(p =>
    (!estado || p.estado === estado) &&
    normalizar(`${p.numeroPedido} ${p.cliente}`).includes(texto)
  )

  function limpiarFiltros() {
    setBusqueda('')
    setEstado('')
  }

  function recargar() {
    setError('')
    setCargando(true)
    setVersion(v => v + 1)
  }

  function abrirFormulario(pedido?: Pedido) {
    setAviso('')
    setFormulario({ pedido })
  }

  function guardado() {
    setAviso(formulario?.pedido ? 'Pedido actualizado.' : 'Pedido creado.')
    setFormulario(null)
    limpiarFiltros()
    recargar()
  }

  async function eliminar(pedido: Pedido) {
    const mensaje = `¿Eliminar el pedido ${pedido.numeroPedido}? 
    El número de pedido quedará reservado y no podrá reutilizarse.`
    
    if (!window.confirm(mensaje)) return
    setEliminando(pedido.id)
    setAviso('')
    try {
      const status = await eliminarPedido(token, pedido.id)
      if (status === 401) return onLogout()
      if (status === 204 || status === 404) {
        setAviso(status === 204 ? 'Pedido eliminado.' : 'El pedido ya no estaba disponible.')
        recargar()
      } else {
        setAviso('No se pudo eliminar el pedido. Inténtalo más tarde.')
      }
    } catch {
      setAviso('Se perdió la conexión. Actualiza la lista antes de volver a intentarlo.')
    } finally {
      setEliminando(null)
    }
  }

  useEffect(() => {
    const controller = new AbortController()
    const { signal } = controller

    async function cargarPedidos() {
      try {
        const datos = await listarPedidos(token, signal)
        if (signal.aborted) return
        if (datos === null) return onLogout()
        setPedidos(datos)
        setEstado(actual => datos.some(p => p.estado === actual) ? actual : '')
      } catch {
        if (!signal.aborted) setError('No se pudieron cargar los pedidos.')
      } finally {
        if (!signal.aborted) setCargando(false)
      }
    }

    cargarPedidos()
    return () => controller.abort()
  }, [token, onLogout, version])

  return (
    <>
      <header className="barra">
        <nav className="contenedor" aria-label="Principal">
          <Link to="/pedidos" className="marca" onClick={limpiarFiltros}>
            <Package /> PedidosService
          </Link>
          <button className="salir" onClick={onLogout}><LogOut /> Cerrar sesión</button>
        </nav>
      </header>

      <main className="contenedor">
        <div className="cabecera">
          <h1>Pedidos</h1>
          <button disabled={eliminando !== null} onClick={() => abrirFormulario()}>
            <Plus /> Nuevo pedido
          </button>
        </div>

        {formulario && (
          <PedidoForm token={token} pedido={formulario.pedido} onLogout={onLogout}
            onCerrar={() => setFormulario(null)} onGuardado={guardado} />
        )}

        {aviso && <p className="aviso" role="status">{aviso}</p>}

        <section className="panel" aria-label="Listado de pedidos">
          <div className="filtros">
            <label className="buscar">
              <Search />
              <input type="search" aria-label="Buscar por número o cliente"
                placeholder="Buscar por número o cliente" value={busqueda}
                onChange={e => setBusqueda(e.target.value)} />
            </label>
            <label className="filtrar">
              <ListFilter />
              <select aria-label="Filtrar por estado" value={estado}
                onChange={e => setEstado(e.target.value)}>
                <option value="">Todos los estados</option>
                {estados.map(valor => <option key={valor}>{valor}</option>)}
              </select>
            </label>
            <button className="icono actualizar" title="Actualizar listado"
              aria-label="Actualizar listado" disabled={cargando || eliminando !== null}
              onClick={() => { setAviso(''); recargar() }}>
              <RefreshCw />
            </button>
          </div>

          {cargando && <p role="status" className="vacio">Cargando pedidos…</p>}
          {error && (
            <div className="vacio" role="alert">
              <p className="error">{error}</p>
              <button onClick={recargar}>Reintentar</button>
            </div>
          )}

          {!cargando && !error && (visibles.length === 0 ? (
            <div className="vacio">
              <PackageOpen />
              {pedidos.length === 0 ? <p>Aún no hay pedidos registrados.</p> : (
                <>
                  <p>No hay pedidos que coincidan con tu búsqueda.</p>
                  <button className="btn-secundario" onClick={limpiarFiltros}>Limpiar filtros</button>
                </>
              )}
            </div>
          ) : (
            <>
              <table aria-label="Pedidos">
                <thead>
                  <tr>
                    <th>N.º de pedido</th>
                    <th>Cliente</th>
                    <th>Fecha</th>
                    <th className="total">Total</th>
                    <th>Estado</th>
                    <th className="opciones">Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  {visibles.map(p => (
                    <tr key={p.id}>
                      <td className="numero">{p.numeroPedido}</td>
                      <td className="cliente">{p.cliente}</td>
                      <td className="fecha">{p.fecha.split('-').reverse().join('/')}</td>
                      <td className="total">{importe.format(p.total)}</td>
                      <td className="situacion">
                        <span className="estado" data-estado={normalizar(p.estado)}>{p.estado}</span>
                      </td>
                      <td className="opciones">
                        <button className="icono" title="Editar" aria-label={`Editar ${p.numeroPedido}`}
                          disabled={eliminando !== null} onClick={() => abrirFormulario(p)}>
                          <Pencil />
                        </button>
                        <button className="icono eliminar" title="Eliminar" aria-label={`Eliminar ${p.numeroPedido}`}
                          disabled={eliminando !== null} onClick={() => eliminar(p)}>
                          <Trash2 />
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
              <footer>{visibles.length} de {pedidos.length} {pedidos.length === 1 ? 'pedido' : 'pedidos'}</footer>
            </>
          ))}
        </section>
      </main>
    </>
  )
}
