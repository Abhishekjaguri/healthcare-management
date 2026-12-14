import axios from 'axios'

export const STORAGE_KEY = 'carepoint.user'

const http = axios.create({ baseURL: '/api' })

http.interceptors.request.use((config) => {
  const user = localStorage.getItem(STORAGE_KEY)
  if (user) config.headers.Authorization = `Bearer ${JSON.parse(user).token}`
  return config
})

http.interceptors.response.use(undefined, (error) => {
  if (error.response?.status === 401 && localStorage.getItem(STORAGE_KEY)) {
    localStorage.removeItem(STORAGE_KEY)
    window.location.assign('/login')
  }
  return Promise.reject(error)
})

export default http
