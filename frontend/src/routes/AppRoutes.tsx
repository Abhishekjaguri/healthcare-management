import { Navigate, Route, Routes } from 'react-router-dom'
import AppLayout from '@/layouts/AppLayout'
import ProtectedRoute from '@/routes/ProtectedRoute'
import LoginPage from '@/features/auth/LoginPage'
import DashboardPage from '@/features/dashboard/DashboardPage'
import PatientsPage from '@/features/patients/PatientsPage'
import PatientFormPage from '@/features/patients/PatientFormPage'
import PatientDetailsPage from '@/features/patients/PatientDetailsPage'
import PreAuthorizationsPage from '@/features/pre-authorizations/PreAuthorizationsPage'
import PreAuthorizationFormPage from '@/features/pre-authorizations/PreAuthorizationFormPage'

export default function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route element={<ProtectedRoute />}>
        <Route element={<AppLayout />}>
          <Route index element={<DashboardPage />} />
          <Route element={<ProtectedRoute roles={['FrontDesk', 'Admin']} />}>
            <Route path="patients" element={<PatientsPage />} />
            <Route path="patients/new" element={<PatientFormPage />} />
            <Route path="patients/:id" element={<PatientDetailsPage />} />
            <Route path="patients/:id/edit" element={<PatientFormPage />} />
            <Route path="pre-authorizations" element={<PreAuthorizationsPage />} />
            <Route path="pre-authorizations/new" element={<PreAuthorizationFormPage />} />
            <Route path="pre-authorizations/:id" element={<PreAuthorizationFormPage />} />
          </Route>
        </Route>
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
