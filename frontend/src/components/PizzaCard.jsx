import { Link } from 'react-router-dom';
import { useFavorites } from '../context/FavoritesContext';
import { useCart } from '../context/CartContext';
import { useToast } from '../context/ToastContext';

export default function PizzaCard({ pizza }) {
  const { isFavorite, toggleFavorite } = useFavorites();
  const { addItem } = useCart();
  const { notify } = useToast();
  const favorite = isFavorite(pizza.id);

  const handleAdd = () => {
    addItem(pizza);
    notify(`«${pizza.name}» добавлена в корзину`);
  };

  return (
    <article className="card">
      <Link to={`/pizzas/${pizza.id}`}>
        <img
          className="card-image"
          src={pizza.imageUrl || '/images/pizza.svg'}
          alt={pizza.name}
          loading="lazy"
        />
        <h3>{pizza.name}</h3>
        <p className="desc">{pizza.description}</p>
        <p className="price">{pizza.price} ₽</p>
      </Link>
      <div className="card-actions">
        <button onClick={() => toggleFavorite(pizza)}>
          {favorite ? '❤️ В избранном' : '🤍 В избранное'}
        </button>
        <button onClick={handleAdd}>В корзину</button>
      </div>
    </article>
  );
}
