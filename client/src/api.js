import axios from 'axios'

const api = axios.create({ baseURL: '/api' })

export async function login(credentials) {
  const response = await api.post('/auth/login', credentials)
  return response.data
}

export async function listCourses(token) {
  const response = await api.get('/courses', {
    headers: { Authorization: `Bearer ${token}` },
  })
  return response.data
}
export async function register(account) {
  await api.post('/auth/register', account)
}
export async function createCourse(token, course) {
  const response = await api.post('/courses', course, {
    headers: { Authorization: `Bearer ${token}` },
  })
  return response.data
}

export async function updateCourse(token, id, course) {
  await api.put(`/courses/${id}`, course, {
    headers: { Authorization: `Bearer ${token}` },
  })
}

export async function deleteCourse(token, id) {
  await api.delete(`/courses/${id}`, {
    headers: { Authorization: `Bearer ${token}` },
  })
}