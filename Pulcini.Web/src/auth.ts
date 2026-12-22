let adminAccessToken: string | null = null
let tokenExpiresAt = 0

export function setAdminSession(accessToken: string, expiresAt: number) {
  adminAccessToken = accessToken
  tokenExpiresAt = expiresAt
}

export function clearAdminSession() {
  adminAccessToken = null
  tokenExpiresAt = 0
}

export function getApiAccessToken() {
  if (!adminAccessToken || Date.now() >= tokenExpiresAt) {
    clearAdminSession()
    throw new Error('Administratora sesija ir beigusies. Piesakieties vēlreiz.')
  }
  return adminAccessToken
}
