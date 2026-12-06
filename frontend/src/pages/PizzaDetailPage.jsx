import { useEffect, useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { api } from '../api/client';
import { useCart } from '../context/CartContext';
import { useFavorites } from '../context/FavoritesContext';
import { useToast } from '../context/ToastContext';

export default function PizzaDetailPage() {
  const { id } = useParams();
  const [pizza, setPizza] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const { addItem, countOf } = useCart();
  const { isFavorite, toggleFavorite } = useFavorites();
  const { notify } = useToast();

  useEffect(() => {
    let cancelled = false;
    setLoading(true);

    api
      .getPizza(id)
      .then((data) => {
        if (!cancelled) setPizza(data);
      })
      .catch((err) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [id]);

  if (loading) return <p>Загрузка…</p>;
  if (error) return <p className="error">Ошибка: {error}</p>;
  if (!pizza) return <p>Пицца не найдена.</p>;

  return (
    <div className="detail">
      <h1>{pizza.name}</h1>
      <img
        className="detail-image"
        src={pizza.imageUrl || '/images/pizza.svg'}
        alt={pizza.name}
      />
      <p>{pizza.description}</p>
      <p>
        Цена: <strong>{pizza.price} ₽</strong>
      </p>
      <p>Диаметр: {pizza.diameterCm} см</p>
      {pizza.isVegetarian && <p>🌱 Вегетарианская</p>}
      <div className="card-actions">
        <button
          className={countOf(pizza.id) > 0 ? 'in-cart' : ''}
          onClick={() => {
            addItem(pizza);
            notify(
              countOf(pizza.id) > 0
                ? `Ещё одна «${pizza.name}» — всего в корзине ${countOf(pizza.id) + 1}`
                : `«${pizza.name}» добавлена в корзину`
            );
          }}
        >
          {countOf(pizza.id) > 0 ? `✓ В корзине · ${countOf(pizza.id)}` : 'В корзину'}
        </button>
        <button onClick={() => toggleFavorite(pizza)}>
          {isFavorite(pizza.id) ? '❤️ В избранном' : '🤍 В избранное'}
        </button>
      </div>
      <Link to="/">← Назад в меню</Link>
    </div>
  );
}
