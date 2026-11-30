import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function RegisterForm() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const [form, setForm] = useState({ email: '', password: '', confirm: '' });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const submit = async (event) => {
    event.preventDefault();
    setError('');
    setSuccess('');

    if (form.password !== form.confirm) {
      setError('Пароли не совпадают.');
      return;
    }

    try {
      await register(form.email, form.password);
      setSuccess('Регистрация прошла успешно!');
      navigate('/');
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <form onSubmit={submit} className="form">
      <h2>Регистрация</h2>
      <input
        type="email"
        placeholder="Email"
        value={form.email}
        onChange={(event) => setForm({ ...form, email: event.target.value })}
        required
      />
      <input
        type="password"
        placeholder="Пароль (мин. 6 символов)"
        value={form.password}
        onChange={(event) => setForm({ ...form, password: event.target.value })}
        required
      />
      <input
        type="password"
        placeholder="Повторите пароль"
        value={form.confirm}
        onChange={(event) => setForm({ ...form, confirm: event.target.value })}
        required
      />
      <button type="submit">Зарегистрироваться</button>
      {success && <p className="success">{success}</p>}
      {error && <p className="error">{error}</p>}
    </form>
  );
}
