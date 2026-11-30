import { Link } from 'react-router-dom';
import { useFavorites } from '../context/FavoritesContext';
import { useCart } from '../context/CartContext';

export default function PizzaCard({ pizza }) {
  const { isFavorite, toggleFavorite } = useFavorites();
  const { addItem } = useCart();
  const favorite = isFavorite(pizza.id);

  return (
    <article className="card">
      <Link to={`/pizzas/${pizza.id}`}>
        <h3>{pizza.name}</h3>
        <p className="desc">{pizza.description}</p>
        <p className="price">{pizza.price} ₽</p>
      </Link>
      <div className="card-actions">
        <button onClick={() => toggleFavorite(pizza)}>
          {favorite ? '❤️ В избранном' : '🤍 В избранное'}
        </button>
        <button onClick={() => addItem(pizza)}>В корзину</button>
      </div>
    </article>
  );
}
