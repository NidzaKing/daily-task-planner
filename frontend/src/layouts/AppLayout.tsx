import { Outlet } from 'react-router-dom'
import AIChat from '../components/AIChat/AIChat'

/** Okvir svih stranica za prijavljene: AI chat je jedan i ostaje isti pri promeni stranice. */
const AppLayout = () => (
  <>
    <Outlet />
    <AIChat />
  </>
)

export default AppLayout