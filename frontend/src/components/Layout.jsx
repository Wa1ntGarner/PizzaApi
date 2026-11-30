import { Outlet, NavLink } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useCart } from '../context/CartContext';

export default function Layout() {
  const { user, logout } = useAuth();
  const { count } = useCart();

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
      <footer className="footer">PizzaDash API — учебный проект</footer>
    </div>
  );
}
