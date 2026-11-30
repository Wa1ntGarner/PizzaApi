import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import { useAuth } from '../context/AuthContext';
import PizzaForm from '../components/PizzaForm';

const STATUSES = ['New', 'Cooking', 'Delivering', 'Completed', 'Cancelled'];

export default function AdminPage() {
  const { user } = useAuth();
  const [pizzas, setPizzas] = useState([]);
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [editing, setEditing] = useState(null);

  const loadPizzas = () => {
    setLoading(true);
    setError('');
    api
      .getPizzas({ onlyAvailable: false, pageSize: 100 })
      .then((data) => setPizzas(data.items || []))
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  };

  useEffect(loadPizzas, []);

  useEffect(() => {
    if (user) {
      api
        .getOrders({ pageSize: 100 })
        .then((data) => setOrders(data.items || []))
        .catch(() => {});
    }
  }, [user]);

  if (!user) {
    return (
      <div>
        <h1>Админ-панель</h1>
        <p>
          Требуется вход. <Link to="/login">Войти</Link>
        </p>
      </div>
    );
  }

  if (!user.roles?.includes('Admin')) {
    return (
      <div>
        <h1>Админ-панель</h1>
        <p>Раздел доступен только администратору. Войдите под учётной записью администратора.</p>
      </div>
    );
  }

  const handleDelete = async (id) => {
    if (!window.confirm('Удалить пиццу?')) return;
    try {
      await api.deletePizza(id);
      loadPizzas();
    } catch (err) {
      window.alert(err.message);
    }
  };

  const handleSaved = () => {
    setEditing(null);
    loadPizzas();
  };

  const handleStatusChange = async (orderId, status) => {
    try {
      await api.updateOrderStatus(orderId, status);
      const data = await api.getOrders({ pageSize: 100 });
      setOrders(data.items || []);
    } catch (err) {
      window.alert(err.message);
    }
  };

  return (
    <div>
      <h1>Админ-панель</h1>

      <h2>Пиццы</h2>
      {loading ? (
        <p>Загрузка…</p>
      ) : error ? (
        <p className="error">{error}</p>
      ) : (
        <table className="admin-table">
          <thead>
            <tr>
              <th>Id</th>
              <th>Название</th>
              <th>Цена</th>
              <th>Доступна</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {pizzas.map((pizza) => (
              <tr key={pizza.id}>
                <td>{pizza.id}</td>
                <td>{pizza.name}</td>
                <td>{pizza.price} ₽</td>
                <td>{pizza.isAvailable ? 'Да' : 'Нет'}</td>
                <td>
                  <button onClick={() => setEditing(pizza)}>Изменить</button>{' '}
                  <button onClick={() => handleDelete(pizza.id)}>Удалить</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      <h2>{editing === 'new' ? 'Новая пицца' : editing ? `Изменить: ${editing.name}` : 'Добавить пиццу'}</h2>
      {editing ? (
        <PizzaForm
          pizza={editing === 'new' ? null : editing}
          onSaved={handleSaved}
          onCancel={() => setEditing(null)}
        />
      ) : (
        <button onClick={() => setEditing('new')}>+ Добавить пиццу</button>
      )}

      <h2>Заказы</h2>
      {orders.length === 0 ? (
        <p>Заказов пока нет.</p>
      ) : (
        <table className="admin-table">
          <thead>
            <tr>
              <th>Id</th>
              <th>Клиент</th>
              <th>Сумма</th>
              <th>Статус</th>
              <th>Сменить статус</th>
            </tr>
          </thead>
          <tbody>
            {orders.map((order) => (
              <tr key={order.id}>
                <td>{order.id}</td>
                <td>{order.customerName}</td>
                <td>{order.totalPrice} ₽</td>
                <td>{order.status}</td>
                <td>
                  <select
                    value={order.status}
                    onChange={(event) => handleStatusChange(order.id, event.target.value)}
                  >
                    {STATUSES.map((status) => (
                      <option key={status} value={status}>
                        {status}
                      </option>
                    ))}
                  </select>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}
