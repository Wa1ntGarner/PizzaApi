import { useState } from 'react';
import { api } from '../api/client';

export default function PizzaForm({ pizza, onSaved, onCancel }) {
  const [form, setForm] = useState({
    name: pizza?.name || '',
    description: pizza?.description || '',
    price: pizza?.price ?? '',
    diameterCm: pizza?.diameterCm ?? 30,
    isVegetarian: pizza?.isVegetarian ?? false,
    isAvailable: pizza?.isAvailable ?? true,
    imageUrl: pizza?.imageUrl || '',
  });
  const [error, setError] = useState('');

  const update = (field) => (event) => {
    const value =
      event.target.type === 'checkbox' ? event.target.checked : event.target.value;
    setForm({ ...form, [field]: value });
  };

  const submit = async (event) => {
    event.preventDefault();
    setError('');

    const payload = {
      ...form,
      price: Number(form.price),
      diameterCm: Number(form.diameterCm),
    };

    try {
      if (pizza) {
        await api.updatePizza(pizza.id, payload);
      } else {
        await api.createPizza(payload);
      }
      onSaved();
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <form onSubmit={submit} className="form">
      <h3>{pizza ? 'Изменить пиццу' : 'Новая пицца'}</h3>
      <input placeholder="Название" value={form.name} onChange={update('name')} required />
      <input placeholder="Описание" value={form.description} onChange={update('description')} />
      <input
        type="number"
        placeholder="Цена"
        min="1"
        value={form.price}
        onChange={update('price')}
        required
      />
      <input
        type="number"
        placeholder="Диаметр (см)"
        min="20"
        max="45"
        value={form.diameterCm}
        onChange={update('diameterCm')}
        required
      />
      <label>
        <input type="checkbox" checked={form.isVegetarian} onChange={update('isVegetarian')} />{' '}
        Вегетарианская
      </label>
      <input
        placeholder="Адрес изображения (/images/margarita.svg)"
        value={form.imageUrl}
        onChange={update('imageUrl')}
      />
      {pizza && (
        <label>
          <input type="checkbox" checked={form.isAvailable} onChange={update('isAvailable')} />{' '}
          Доступна в меню
        </label>
      )}
      <div className="card-actions">
        <button type="submit">{pizza ? 'Сохранить' : 'Добавить'}</button>
        {onCancel && (
          <button type="button" onClick={onCancel}>
            Отмена
          </button>
        )}
      </div>
      {error && <p className="error">{error}</p>}
    </form>
  );
}
