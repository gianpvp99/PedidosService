import { useEffect, useRef, useState, type SubmitEvent } from 'react'
import { guardarPedido } from '../services/pedidoService'
import type { Pedido } from '../types/Pedido'

interface Props {
  token: string
  pedido?: Pedido
  onCerrar: () => void
  onGuardado: () => void
  onLogout: () => void
}

export default function PedidoForm({ token, pedido, onCerrar, onGuardado, onLogout }: Props) {
  const modal = useRef<HTMLDialogElement>(null)
  const [guardando, setGuardando] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    const dialogo = modal.current!
    dialogo.showModal()
    return () => dialogo.close()
  }, [])

  async function guardar(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault()
    if (guardando) return

    const form = new FormData(e.currentTarget)
    const datos = {
      numeroPedido: String(form.get('numeroPedido')).trim(),
      cliente: String(form.get('cliente')).trim(),
      fecha: String(form.get('fecha')),
      total: Number(form.get('total')),
      estado: pedido ? String(form.get('estado')).trim() : undefined
    }

    setGuardando(true)
    setError('')

    try {
      const status = await guardarPedido(token, datos, pedido?.id)
      if (status === 401) return onLogout()
      if (status === 201 || status === 204) return onGuardado()

      if (status === 409) setError('Este número de pedido ya fue utilizado, incluso si el pedido fue eliminado.')
      else if (status === 400) setError('Revisa los datos del pedido.')
      else if (status === 404) setError('El pedido ya no está disponible.')
      else setError('No se pudo guardar el pedido. Inténtalo más tarde.')
    } catch {
      setError('Se perdió la conexión. Comprueba el listado antes de reintentar.')
    } finally {
      setGuardando(false)
    }
  }

  return (
    <dialog ref={modal} className="pedido-form" aria-labelledby="titulo-pedido"
      onCancel={e => guardando ? e.preventDefault() : onCerrar()}>
      <form onSubmit={guardar}>
        <h2 id="titulo-pedido">{pedido ? 'Editar pedido' : 'Nuevo pedido'}</h2>

        <label htmlFor="numeroPedido">Número de pedido</label>
        <input id="numeroPedido" name="numeroPedido" required maxLength={50}
          defaultValue={pedido?.numeroPedido} />

        <label htmlFor="cliente">Cliente</label>
        <input id="cliente" name="cliente" required maxLength={150}
          defaultValue={pedido?.cliente} />

        <label htmlFor="fecha">Fecha</label>
        <input id="fecha" name="fecha" type="date" required defaultValue={pedido?.fecha} />

        <label htmlFor="total">Total</label>
        <input id="total" name="total" type="number" required min="0.01"
          max="99999999.99" step="0.01" defaultValue={pedido?.total} />

        {pedido && (
          <>
            <label htmlFor="estado">Estado</label>
            <input id="estado" name="estado" required maxLength={50}
              defaultValue={pedido.estado} />
          </>
        )}

        {error && <p role="alert" className="error">{error}</p>}

        <div className="acciones">
          <button type="button" className="btn-secundario" disabled={guardando}
            onClick={onCerrar}>Cancelar</button>
          <button type="submit" disabled={guardando}>
            {guardando ? 'Guardando…' : 'Guardar'}
          </button>
        </div>
      </form>
    </dialog>
  )
}
