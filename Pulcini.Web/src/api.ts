export type Schedule = {
  weekday: string
  startTime: string
  endTime: string
}

export type Institution = {
  id: number
  name: string
  address: string
  district?: string
  phone?: string
  email?: string
  website?: string
}

export type Activity = {
  id: number
  name: string
  groupName?: string
  room?: string
  teacher?: string
  description?: string
  minimumAge?: number
  maximumAge?: number
  price?: number
  pricePeriod?: string
  contact?: string
  sourceUrl: string
  verifiedAt: string
  verificationNotes?: string
  isActive: boolean
  category: string
  institution: Institution
  schedules: Schedule[]
}

import { getApiAccessToken } from './auth'

export type ActivityPage = {
  items: Activity[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export type ActivityForm = {
  name: string
  groupName: string
  room: string
  teacher: string
  description: string
  minimumAge: number | null
  maximumAge: number | null
  price: number | null
  pricePeriod: string
  contact: string
  sourceUrl: string
  verifiedAt: string | null
  verificationNotes: string
  categoryId: number
  institutionId: number
  isActive: boolean
  schedules: Schedule[]
}

const API_BASE_URL = (import.meta.env.VITE_API_URL ?? (import.meta.env.PROD ? window.location.origin : 'http://localhost:5257')).replace(/\/+$/, '')
const API_URL = `${API_BASE_URL}/api`

async function request<T>(path: string, options?: RequestInit, authenticated = false): Promise<T> {
  const headers = new Headers(options?.headers)
  headers.set('Content-Type', 'application/json')
  if (authenticated) headers.set('Authorization', `Bearer ${await getApiAccessToken()}`)

  const response = await fetch(`${API_URL}${path}`, { ...options, headers })

  if (response.status === 401) {
    throw new Error(path === '/admin/login'
      ? 'Nepareizs administratora lietotājvārds vai parole.'
      : 'Administratora sesija ir beigusies. Piesakieties vēlreiz.')
  }
  if (response.status === 403) {
    throw new Error('Šim kontam nav tiesību mainīt pulciņu datus.')
  }
  if (!response.ok) {
    const body = await response.json().catch(() => null)
    throw new Error(body?.message ?? 'Pieprasījuma izpilde neizdevās.')
  }

  if (response.status === 204) return undefined as T
  return response.json()
}

export type AdminSession = {
  accessToken: string
  username: string
  expiresAt: string
}

export function loginAdmin(username: string, password: string) {
  return request<AdminSession>('/admin/login', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  })
}

export function getActivities(params: URLSearchParams) {
  return request<ActivityPage>(`/activities?${params.toString()}`)
}

export function getActivity(id: number) {
  return request<Activity>(`/activities/${id}`)
}

export function getCategories() {
  return request<Array<{ id: number; name: string }>>('/activities/categories')
}

export function getInstitutions() {
  return request<Institution[]>('/activities/institutions')
}

export function getCategoryOptions() {
  return fetch(`${API_URL}/categories`).then(async (response) => {
    if (!response.ok) throw new Error('Neizdevās ielādēt kategorijas.')
    return response.json() as Promise<Array<{ id: number; name: string }>>
  })
}

export function createActivity(activity: ActivityForm) {
  return request<Activity>('/activities', { method: 'POST', body: JSON.stringify(activity) }, true)
}

export function updateActivity(id: number, activity: ActivityForm) {
  return request<Activity>(`/activities/${id}`, { method: 'PUT', body: JSON.stringify(activity) }, true)
}

export function deleteActivity(id: number) {
  return request<void>(`/activities/${id}`, { method: 'DELETE' }, true)
}
