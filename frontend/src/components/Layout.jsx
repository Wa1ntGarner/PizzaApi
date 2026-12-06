import { Outlet, NavLink } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useCart } from '../context/CartContext';
import { useSettings } from '../context/SettingsContext';

export default function Layout() {
  const { user, logout } = useAuth();
  const { count } = useCart();
  const { settings } = useSettings();

  return (
    <div className="app">
      <header className="navbar">
        <NavLink to="/" className="brand">
          PizzaDash 🍕
        </NavLink>
        <nav>
          <NavLink to="/" end className={({ isActive }) => (isActive ? 'active' : '')}>
            Меню
          </NavLink>
          <NavLink to="/constructor" className={({ isActive }) => (isActive ? 'active' : '')}>
            Конструктор
          </NavLink>
          <NavLink to="/promotions" className={({ isActive }) => (isActive ? 'active' : '')}>
            Акции
          </NavLink>
          <NavLink to="/cart" className={({ isActive }) => (isActive ? 'active' : '')}>
            Корзина ({count})
          </NavLink>
          {user?.roles?.includes('Admin') && (
            <NavLink to="/admin" className={({ isActive }) => (isActive ? 'active' : '')}>
              Админ
            </NavLink>
          )}
        </nav>
        <div className="auth">
          <div className="header-info">
            <span className="header-phone">{settings.phone}</span>
            <span className="header-hours">{settings.workingHours}</span>
          </div>
          {user ? (
            <>
              <span className="user-email">{user.email}</span>
              <button onClick={logout}>Выйти</button>
            </>
          ) : (
            <>
              <NavLink to="/login">Войти</NavLink>
              <NavLink to="/register">Регистрация</NavLink>
            </>
          )}
        </div>
      </header>

      <main className="content">
        <Outlet />
      </main>

      <footer className="footer">
        <div className="footer-column">
          <strong>PizzaDash 🍕</strong>
          <span>{settings.address}</span>
          <span>{settings.deliveryInfo}</span>
        </div>
        <div className="footer-column">
          <strong>Часы работы</strong>
          <span>{settings.workingHours}</span>
          <span>Телефон: {settings.phone}</span>
        </div>
        <div className="footer-column">
          <strong>Связаться</strong>
          <span>{settings.email}</span>
          <span>{settings.instagram}</span>
        </div>
        <div className="footer-bottom">PizzaDash API — учебный проект</div>
      </footer>
    </div>
  );
}
