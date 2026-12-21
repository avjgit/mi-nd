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

const API_BASE_URL = (import.meta.env.VITE_API_URL ?? 'http://localhost:5257').replace(/\/+$/, '')
const API_URL = `${API_BASE_URL}/api`

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: { 'Content-Type': 'application/json', ...options?.headers },
  })

  if (!response.ok) {
    const body = await response.json().catch(() => null)
    throw new Error(body?.message ?? 'Pieprasījuma izpilde neizdevās.')
  }

  if (response.status === 204) return undefined as T
  return response.json()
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
  return request<Activity>('/activities', { method: 'POST', body: JSON.stringify(activity) })
}

export function updateActivity(id: number, activity: ActivityForm) {
  return request<Activity>(`/activities/${id}`, { method: 'PUT', body: JSON.stringify(activity) })
}

export function deleteActivity(id: number) {
  return request<void>(`/activities/${id}`, { method: 'DELETE' })
}
