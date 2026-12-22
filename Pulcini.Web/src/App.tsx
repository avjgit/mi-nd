import { useEffect, useState } from 'react'
import type { FormEvent, ReactNode } from 'react'
import { Link, Navigate, Route, Routes, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { createActivity, deleteActivity, getActivity, getActivities, getCategories, getInstitutions, updateActivity } from './api'
import { useAuth } from './useAuth'
import type { Activity, ActivityForm, Institution } from './api'
import './App.css'

const weekdays = ['Pirmdiena', 'Otrdiena', 'Trešdiena', 'Ceturtdiena', 'Piektdiena', 'Sestdiena']

function Layout() {
  const auth = useAuth()
  return <div className="app-shell">
    <header className="topbar">
      <Link className="brand" to="/"><span className="brand-mark">P</span><span>Pulciņi Rīgā</span></Link>
      <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
        {auth.isAdmin
          ? <><span>Administrators: {auth.username}</span><button className="secondary-button" onClick={auth.signOut}>Izrakstīties</button><Link className="primary-button" to="/pievienot">+ Pievienot pulciņu</Link></>
          : <Link className="secondary-button" to="/admin">Administratora pieteikšanās</Link>}
      </div>
    </header>
    {auth.error && <div className="alert error" role="alert" style={{ width: 'min(1180px, calc(100% - 48px))', margin: '12px auto' }}>{auth.error}</div>}
    <Routes>
      <Route path="/" element={<Catalogue />} />
      <Route path="/pulcins/:id" element={<ActivityDetails />} />
      <Route path="/admin" element={<AdminLoginPage />} />
      <Route path="/pievienot" element={<AdminOnly><ActivityFormPage /></AdminOnly>} />
      <Route path="/rediget/:id" element={<AdminOnly><ActivityFormPage /></AdminOnly>} />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  </div>
}

function AdminLoginPage() {
  const auth = useAuth()
  const navigate = useNavigate()
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const submit = async (event: FormEvent) => {
    event.preventDefault()
    if (await auth.signIn(username, password)) navigate('/')
  }

  return <main className="main-content">
    <Link className="back-link" to="/">← Atpakaļ uz sarakstu</Link>
    <form className="form-card" onSubmit={submit} style={{ maxWidth: 480, margin: '0 auto' }}>
      <h1>Administratora pieteikšanās</h1>
      <p>Administratora piekļuvi nodrošina lietotājvārds un parole.</p>
      {auth.error && <div className="alert error" role="alert">{auth.error}</div>}
      <div className="form-grid" style={{ gridTemplateColumns: '1fr' }}>
        <label>Lietotājvārds<input autoComplete="username" required maxLength={100} value={username} onChange={(event) => setUsername(event.target.value)} /></label>
        <label>Parole<input type="password" autoComplete="current-password" required maxLength={256} value={password} onChange={(event) => setPassword(event.target.value)} /></label>
      </div>
      <div className="form-actions"><button className="primary-button" type="submit">Pieteikties</button></div>
    </form>
  </main>
}

function AdminOnly({ children }: { children: ReactNode }) {
  const auth = useAuth()
  if (auth.isAdmin) return children
  return <main className="main-content"><section className="empty-state">
    <h1>Šī darbība paredzēta administratoram</h1>
    <p>Lai pievienotu vai mainītu pulciņus, piesakieties administratora kontā.</p>
    <Link className="primary-button" to="/admin">Pieteikties</Link>
  </section></main>
}

function Catalogue() {
  const [params, setParams] = useSearchParams()
  const [categories, setCategories] = useState<Array<{ id: number; name: string }>>([])
  const [page, setPage] = useState<Awaited<ReturnType<typeof getActivities>> | null>(null)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)
  useEffect(() => { getCategories().then(setCategories).catch((e) => setError(e.message)) }, [])
  useEffect(() => { setLoading(true); setError(''); getActivities(params).then(setPage).catch((e) => setError(e.message)).finally(() => setLoading(false)) }, [params])
  const setFilter = (key: string, value: string) => { const next = new URLSearchParams(params); if (value) next.set(key, value); else next.delete(key); next.set('page', '1'); setParams(next) }
  const goToPage = (nextPage: number) => { const next = new URLSearchParams(params); next.set('page', String(nextPage)); setParams(next) }
    return <main className="main-content"><section className="hero-panel"><div><p className="eyebrow">Aktivitātes bērniem un jauniešiem</p><h1>Atrodi sev piemērotāko pulciņu</h1></div><div className="search-box"><input aria-label="Meklēt pulciņu" value={params.get('search') ?? ''} onChange={(e) => setFilter('search', e.target.value)} placeholder="Meklēt, piemēram, robotiku" /></div></section>
  <section className="filter-bar" aria-label="Filtri"><label>Kategorija<select value={params.get('category') ?? ''} onChange={(e) => setFilter('category', e.target.value)}><option value="">Visas kategorijas</option>{categories.map((category) => <option key={category.id} value={category.name}>{translateCategory(category.name)}</option>)}</select></label><label>Vecums<input type="number" min="1" max="100" value={params.get('age') ?? ''} onChange={(e) => setFilter('age', e.target.value)} placeholder="Piem., 9" /></label><label>Nedēļas diena<select value={params.get('weekday') ?? ''} onChange={(e) => setFilter('weekday', e.target.value)}><option value="">Jebkurā dienā</option>{weekdays.map((weekday) => <option key={weekday}>{weekday}</option>)}</select></label><button className="clear-button" onClick={() => setParams({ page: '1', pageSize: '12' })}>Notīrīt filtrus</button></section>
  {error && <div className="alert error">{error}</div>}{loading ? <div className="loading">Ielādē pulciņus…</div> : <><div className="results-heading"><h2>{page?.total ?? 0} atrasti pulciņi</h2></div><div className="activity-grid">{page?.items.map((activity) => <ActivityCard key={activity.id} activity={activity} />)}</div>{page && page.totalPages > 1 && <nav className="pagination"><button disabled={page.page <= 1} onClick={() => goToPage(page.page - 1)}>← Iepriekšējā</button><span>{page.page}. no {page.totalPages}</span><button disabled={page.page >= page.totalPages} onClick={() => goToPage(page.page + 1)}>Nākamā →</button></nav>}{page?.items.length === 0 && <div className="empty-state"><h3>Nav atrastu pulciņu</h3><p>Mainiet meklēšanas nosacījumus vai tīriet filtrus.</p></div>}</>}</main>
}

function ActivityCard({ activity }: { activity: Activity }) {
  return <article className="activity-card"><div className="card-top"><span className="category-pill">{translateCategory(activity.category)}</span><span className="age-label">{ageRange(activity.minimumAge, activity.maximumAge)}</span></div><h3>{activity.name}</h3>{activity.groupName && <p className="group-name">{activity.groupName}</p>}<p className="card-institution">📍 {activity.institution.address}</p>{activity.schedules.length > 0 && <div className="schedule-preview">{activity.schedules.slice(0, 2).map((schedule, index) => <span key={index}>{schedule.weekday} · {schedule.startTime}–{schedule.endTime}</span>)}</div>}<Link className="card-link" to={`/pulcins/${activity.id}`}>Skatīt pulciņu →</Link></article>
}

function ActivityDetails() {
  const { id } = useParams(); const navigate = useNavigate(); const auth = useAuth(); const [activity, setActivity] = useState<Activity | null>(null); const [error, setError] = useState('')
  useEffect(() => { getActivity(Number(id)).then(setActivity).catch((e) => setError(e.message)) }, [id])
  const remove = async () => {
    if (!window.confirm('Vai tiešām deaktivizēt šo pulciņu?')) return
    try {
      await deleteActivity(Number(id))
      navigate('/')
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Pulciņu neizdevās deaktivizēt.')
    }
  }
  if (error) return <main className="main-content"><div className="alert error">{error}</div></main>
  if (!activity) return <main className="main-content"><div className="loading">Ielādē informāciju…</div></main>
  return <main className="main-content"><Link className="back-link" to="/">← Atpakaļ uz sarakstu</Link><article className="detail-card"><div className="detail-header"><div><span className="category-pill">{translateCategory(activity.category)}</span><h1>{activity.name}</h1>{activity.groupName && <p className="detail-group">{activity.groupName}</p>}</div>{auth.isAdmin && <div className="detail-actions"><Link className="secondary-button" to={`/rediget/${activity.id}`}>Rediģēt</Link><button className="danger-button" onClick={() => void remove()}>Deaktivizēt</button></div>}</div><div className="detail-grid"><section><h2>Informācija</h2><dl><dt>Iestāde</dt><dd>{activity.institution.name}</dd><dt>Adrese</dt><dd>{activity.institution.address}</dd>{activity.room && <><dt>Telpa</dt><dd>{activity.room}</dd></>}{activity.teacher && <><dt>Pedagogs</dt><dd>{activity.teacher}</dd></>}<dt>Vecums</dt><dd>{ageRange(activity.minimumAge, activity.maximumAge)}</dd><dt>Maksa</dt><dd>{activity.price == null ? 'Nav norādīta' : `${activity.price} €${activity.pricePeriod ? ` / ${activity.pricePeriod}` : ''}`}</dd>{activity.contact && <><dt>Kontakti</dt><dd>{activity.contact}</dd></>}</dl></section><section><h2>Grafiks</h2>{activity.schedules.length > 0 ? <div className="schedule-list">{activity.schedules.map((schedule, index) => <div key={index}><strong>{schedule.weekday}</strong><span>{schedule.startTime}–{schedule.endTime}</span></div>)}</div> : <p>Grafiks nav norādīts.</p>}</section></div><footer className="source-footer"><span>Pārbaudīts: {activity.verifiedAt}</span>{activity.sourceUrl && <a href={activity.sourceUrl} target="_blank" rel="noreferrer">Skatīt avotu ↗</a>}</footer></article></main>
}

function ActivityFormPage() {
  const { id } = useParams(); const navigate = useNavigate(); const editing = Boolean(id)
  const [categories, setCategories] = useState<Array<{ id: number; name: string }>>([]); const [institutions, setInstitutions] = useState<Institution[]>([]); const [error, setError] = useState('')
  const [form, setForm] = useState<ActivityForm>({ name: '', groupName: '', room: '', teacher: '', description: '', minimumAge: null, maximumAge: null, price: null, pricePeriod: '', contact: '', sourceUrl: '', verifiedAt: '2026-12-01', verificationNotes: '', categoryId: 0, institutionId: 0, isActive: true, schedules: [] })
  useEffect(() => { Promise.all([getCategories(), getInstitutions()]).then(async ([cats, insts]) => { setCategories(cats); setInstitutions(insts); if (id) { const activity = await getActivity(Number(id)); setForm({ name: activity.name, groupName: activity.groupName ?? '', room: activity.room ?? '', teacher: activity.teacher ?? '', description: activity.description ?? '', minimumAge: activity.minimumAge ?? null, maximumAge: activity.maximumAge ?? null, price: activity.price ?? null, pricePeriod: activity.pricePeriod ?? '', contact: activity.contact ?? '', sourceUrl: activity.sourceUrl, verifiedAt: activity.verifiedAt, verificationNotes: activity.verificationNotes ?? '', categoryId: cats.find((category) => category.name === activity.category)?.id ?? cats[0]?.id ?? 0, institutionId: activity.institution.id, isActive: activity.isActive, schedules: activity.schedules }) } else setForm((current) => ({ ...current, categoryId: cats[0]?.id ?? 0, institutionId: insts[0]?.id ?? 0 })) }).catch((e) => setError(e.message)) }, [id])
  const updateField = (key: keyof ActivityForm, value: ActivityForm[keyof ActivityForm]) => setForm((current) => ({ ...current, [key]: value }))
  const addSchedule = () => setForm((current) => ({ ...current, schedules: [...current.schedules, { weekday: 'Pirmdiena', startTime: '15:00', endTime: '16:00' }] }))
  const updateSchedule = (index: number, key: 'weekday' | 'startTime' | 'endTime', value: string) => setForm((current) => ({ ...current, schedules: current.schedules.map((schedule, i) => i === index ? { ...schedule, [key]: value } : schedule) }))
  const submit = async (event: FormEvent) => { event.preventDefault(); setError(''); try { const saved = editing ? await updateActivity(Number(id), form) : await createActivity(form); navigate(`/pulcins/${saved.id}`) } catch (e) { setError(e instanceof Error ? e.message : 'Datu saglabāšana neizdevās.') } }
  return <main className="main-content"><Link className="back-link" to={editing ? `/pulcins/${id}` : '/'}>← Atpakaļ</Link><form className="form-card" onSubmit={submit}><h1>{editing ? 'Rediģēt pulciņu' : 'Pievienot pulciņu'}</h1>{error && <div className="alert error">{error}</div>}<div className="form-grid"><label>Nosaukums *<input required maxLength={200} value={form.name} onChange={(e) => updateField('name', e.target.value)} /></label><label>Grupa<input value={form.groupName} onChange={(e) => updateField('groupName', e.target.value)} /></label><label>Kategorija<select value={form.categoryId} onChange={(e) => updateField('categoryId', Number(e.target.value))}>{categories.map((category) => <option key={category.id} value={category.id}>{translateCategory(category.name)}</option>)}</select></label><label>Iestāde<select value={form.institutionId} onChange={(e) => updateField('institutionId', Number(e.target.value))}>{institutions.map((institution) => <option key={institution.id} value={institution.id}>{institution.name}</option>)}</select></label><label>Telpa<input value={form.room} onChange={(e) => updateField('room', e.target.value)} /></label><label>Pedagogs<input value={form.teacher} onChange={(e) => updateField('teacher', e.target.value)} /></label><label>Minimālais vecums<input type="number" min="0" max="100" value={form.minimumAge ?? ''} onChange={(e) => updateField('minimumAge', e.target.value === '' ? null : Number(e.target.value))} /></label><label>Maksimālais vecums<input type="number" min="0" max="100" value={form.maximumAge ?? ''} onChange={(e) => updateField('maximumAge', e.target.value === '' ? null : Number(e.target.value))} /></label><label>Maksa (€)<input type="number" min="0" step="0.01" value={form.price ?? ''} onChange={(e) => updateField('price', e.target.value === '' ? null : Number(e.target.value))} /></label><label>Maksas periods<input value={form.pricePeriod} onChange={(e) => updateField('pricePeriod', e.target.value)} placeholder="mēnesī, nodarbībā" /></label><label className="wide">Kontakti<input value={form.contact} onChange={(e) => updateField('contact', e.target.value)} /></label><label className="wide">Avots (URL)<input type="url" value={form.sourceUrl} onChange={(e) => updateField('sourceUrl', e.target.value)} /></label><label>Avota pārbaudes datums<input type="date" value={form.verifiedAt ?? ''} onChange={(e) => updateField('verifiedAt', e.target.value || null)} /></label><label className="wide">Apraksts<textarea rows={4} value={form.description} onChange={(e) => updateField('description', e.target.value)} /></label></div><div className="schedule-editor"><div className="section-heading"><h2>Grafiks</h2><button type="button" className="secondary-button" onClick={addSchedule}>+ Pievienot dienu</button></div>{form.schedules.map((schedule, index) => <div className="schedule-row" key={index}><select value={schedule.weekday} onChange={(e) => updateSchedule(index, 'weekday', e.target.value)}>{weekdays.map((day) => <option key={day}>{day}</option>)}</select><input type="time" value={schedule.startTime} onChange={(e) => updateSchedule(index, 'startTime', e.target.value)} /><input type="time" value={schedule.endTime} onChange={(e) => updateSchedule(index, 'endTime', e.target.value)} /><button type="button" className="remove-button" onClick={() => setForm((current) => ({ ...current, schedules: current.schedules.filter((_, i) => i !== index) }))}>Noņemt</button></div>)}</div><div className="form-actions"><button type="button" className="secondary-button" onClick={() => navigate(-1)}>Atcelt</button><button type="submit" className="primary-button">{editing ? 'Saglabāt izmaiņas' : 'Pievienot pulciņu'}</button></div></form></main>
}

function ageRange(minimum?: number, maximum?: number) { if (minimum == null && maximum == null) return 'Vecums nav norādīts'; if (minimum != null && maximum != null) return `${minimum}–${maximum} gadi`; if (minimum != null) return `No ${minimum} gadiem`; return `Līdz ${maximum} gadiem` }
function translateCategory(category: string) { const translations: Record<string, string> = { 'Engineering and technology': 'Inženierzinātnes un tehnoloģijas', 'Robotics and programming': 'Robotika un programmēšana', 'Science and mathematics': 'Zinātne un matemātika', 'Dance': 'Dejas', 'Art and creativity': 'Māksla un radošums', 'Languages': 'Valodas', 'Sports': 'Sports', 'Outdoor activities': 'Aktivitātes dabā', 'Media and digital arts': 'Vizuālā māksla un digitālais saturs', 'Other': 'Citi' }; return translations[category] ?? category }

export default Layout
