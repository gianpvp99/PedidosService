interface Sesion {
  token: string
  expiresIn: number
}

export async function iniciarSesion(
  email: string,
  password: string
): Promise<Sesion> {
  const response = await fetch('/auth/login', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({ email, password })
  })

  if (response.status === 401) {
    throw new Error('Correo o contraseña incorrectos')
  }

  if (response.status === 429) {
    throw new Error('Demasiados intentos. Intenta nuevamente en un minuto')
  }

  if (!response.ok) {
    throw new Error('No se pudo iniciar sesión')
  }

  return response.json()
}