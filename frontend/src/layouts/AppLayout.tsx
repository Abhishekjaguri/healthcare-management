import { LogOut } from 'lucide-react'
import { NavLink, Outlet, useLocation } from 'react-router-dom'
import { navigation, roleLabels } from '@/config/navigation'
import { useAuth } from '@/context/AuthContext'

export default function AppLayout() {
  const { user, logout } = useAuth()
  const { pathname } = useLocation()
  const items = navigation.filter((item) => user && item.roles.includes(user.role))

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand-mark">+</span>
          CarePoint
        </div>
        <nav>
          {items.map(({ path, label, icon: Icon }) => (
            <NavLink key={path} to={path} end className="nav-link">
              <Icon size={18} />
              {label}
            </NavLink>
          ))}
        </nav>
        <div className="sidebar-user">
          <div>
            <strong>{user?.fullName}</strong>
            <span>{user && roleLabels[user.role]}</span>
          </div>
          <button className="icon-button" onClick={logout} title="Sign out" aria-label="Sign out">
            <LogOut size={18} />
          </button>
        </div>
      </aside>
      <main className={pathname === '/hrms' ? 'content wide' : 'content'}>
        <Outlet />
      </main>
    </div>
  )
}
