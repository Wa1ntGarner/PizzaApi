import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useCart } from '../context/CartContext';
import { useAuth } from '../context/AuthContext';
import { api } from '../api/client';
import { useToast } from '../context/ToastContext';

export default function CartPage() {
  const { items, updateQuantity, removeItem, clear, total } = useCart();
  const { user } = useAuth();
  const { notify } = useToast();
  const [form, setForm] = useState({ customerName: '', customerPhone: '', address: '' });
  const [status, setStatus] = useState('');
  const [error, setError] = useState('');

  // Пустая корзина показывается только до оформления заказа:
  // после успешного заказа пользователь должен увидеть номер и сумму заказа.
  if (items.length === 0 && !status) {
    return (
      <div>
        <h1>Корзина</h1>
        <p>Корзина пуста.</p>
        <Link to="/">В меню</Link>
      </div>
    );
  }

  const update = (field) => (event) => setForm({ ...form, [field]: event.target.value });

  const submit = async (event) => {
    event.preventDefault();
    setError('');
    setStatus('');

    if (!user) {
      setError('Для оформления заказа войдите в систему.');
      return;
    }

    try {
      const order = await api.createOrder({
        ...form,
        items: items.map((item) => ({
          pizzaId: item.pizzaId,
          quantity: item.quantity,
          customName: item.ingredientIds ? item.name.slice(0, 100) : null,
          ingredientIds: item.ingredientIds || null,
        })),
      });
      setStatus(`Заказ №${order.id} оформлен! Итого: ${order.totalPrice} ₽.`);
      notify(`Заказ №${order.id} оформлен на сумму ${order.totalPrice} ₽`);
      clear();
    } catch (err) {
      setError(err.message);
      notify(err.message, 'error');
    }
  };

  return (
    <div>
      <h1>Корзина</h1>

      {status && <p className="success">{status}</p>}

      {items.length > 0 && (
        <>
          {items.map((item) => (
            <div key={item.key} className="cart-row">
              <span style={{ flex: 1 }}>
                {item.name}
                {item.ingredientIds && <span className="cart-custom"> · своя пицца</span>}
              </span>
              <input
                type="number"
                min="1"
                max="20"
                value={item.quantity}
                onChange={(event) => updateQuantity(item.key, Number(event.target.value))}
              />
              <span>{item.price * item.quantity} ₽</span>
              <button onClick={() => removeItem(item.key)}>✕</button>
            </div>
          ))}
          <p>
            Итого: <strong>{total} ₽</strong>
          </p>

          {!user && (
            <p>
              Чтобы оформить заказ, <Link to="/login">войдите</Link> или{' '}
              <Link to="/register">зарегистрируйтесь</Link>.
            </p>
          )}

          <form onSubmit={submit} className="form" style={{ maxWidth: '100%' }}>
            <input placeholder="Имя" value={form.customerName} onChange={update('customerName')} required />
            <input placeholder="Телефон" value={form.customerPhone} onChange={update('customerPhone')} required />
            <input placeholder="Адрес доставки" value={form.address} onChange={update('address')} required />
            <button type="submit">Оформить заказ</button>
          </form>
        </>
      )}

      {items.length === 0 && status && <Link to="/">Вернуться в меню</Link>}

      {error && <p className="error">{error}</p>}
    </div>
  );
}
