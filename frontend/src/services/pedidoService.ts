import type { Pedido } from '../types/Pedido'

export async function listarPedidos(
  token: string,
  signal: AbortSignal
): Promise<Pedido[] | null> {

  const response = await fetch('/api/pedidos', {
    headers: {
      Authorization: `Bearer ${token}`
    },
    signal
  })

  if (response.status === 401) {
    return null
  }

  if (!response.ok) {
    throw new Error('Error al obtener los pedidos')
  }

  return response.json()
}

type DatosPedido = Omit<Pedido, 'id' | 'estado'> & {
  estado?: string
}

export async function guardarPedido(
  token: string,
  datos: DatosPedido,
  id?: number
) {
  const creando = id === undefined
  const url = creando ? '/api/pedidos' : `/api/pedidos/${id}`

  const response = await fetch(url, {
    method: creando ? 'POST' : 'PUT',
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(datos)
  })

  return response.status
}

export async function eliminarPedido(token: string, id: number) {
  const response = await fetch(`/api/pedidos/${id}`, {
    method: 'DELETE',
    headers: {
      Authorization: `Bearer ${token}`
    }
  })

  return response.status
}