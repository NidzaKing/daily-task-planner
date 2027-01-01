import { Navigate, Route, Routes } from 'react-router-dom'
import { GuestRoute, ProtectedRoute } from './auth/RouteGuards'
import AppLayout from './layouts/AppLayout'
import ForgotPassword from './pages/auth/ForgotPassword'
import Login from './pages/auth/Login'
import Signup from './pages/auth/Signup'
import Month from './pages/month/Month'
import LogoSplash from './pages/splash/LogoSplash'
import AddTask from './pages/tasks/AddTask'
import TasksPage from './pages/tasks/TasksPage'
import UpdateUser from './pages/user/UpdateUser'
import UserProfile from './pages/user/UserProfile'
import Week from './pages/week/Week'

const App = () => {
  return (
    <Routes>
      <Route path="/" element={<LogoSplash />} />

      <Route element={<GuestRoute />}>
        <Route path="/login" element={<Login />} />
        <Route path="/signup" element={<Signup />} />
        <Route path="/forgot-password" element={<ForgotPassword />} />
      </Route>

      <Route element={<ProtectedRoute />}>
        <Route element={<AppLayout />}>
          <Route path="/tasks" element={<TasksPage />} />
          <Route path="/add-task" element={<AddTask />} />
          <Route path="/week" element={<Week />} />
          <Route path="/month" element={<Month />} />
          <Route path="/user" element={<UserProfile />} />
          <Route path="/update-user" element={<UpdateUser />} />
        </Route>
      </Route>

      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}

export default App