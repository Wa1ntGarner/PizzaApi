import { Link } from 'react-router-dom';
import { useFavorites } from '../context/FavoritesContext';
import { useCart } from '../context/CartContext';
import { useToast } from '../context/ToastContext';

export default function PizzaCard({ pizza }) {
  const { isFavorite, toggleFavorite } = useFavorites();
  const { addItem, countOf } = useCart();
  const { notify } = useToast();
  const favorite = isFavorite(pizza.id);
  const inCart = countOf(pizza.id);

  const handleAdd = () => {
    addItem(pizza);
    notify(
      inCart > 0
        ? `Ещё одна «${pizza.name}» — всего в корзине ${inCart + 1}`
        : `«${pizza.name}» добавлена в корзину`
    );
  };

  return (
    <article className="card">
      <Link to={`/pizzas/${pizza.id}`} className="card-link">
        <div className="card-media">
          <img
            className="card-image"
            src={pizza.imageUrl || '/images/pizza.svg'}
            alt={pizza.name}
            loading="lazy"
          />
          <div className="card-badges">
            {pizza.isVegetarian && <span className="badge badge-green">🌱 Вегетарианская</span>}
            {pizza.isSpicy && <span className="badge badge-red">🌶 Острая</span>}
            {!pizza.isAvailable && <span className="badge badge-grey">Нет в наличии</span>}
          </div>
          {inCart > 0 && <span className="card-in-cart">В корзине · {inCart}</span>}
        </div>

        <div className="card-body">
          <div className="card-title-row">
            <h3>{pizza.name}</h3>
            <span className="card-price">{pizza.price} ₽</span>
          </div>
          <p className="desc">{pizza.description}</p>
          <ul className="card-meta">
            <li>⌀ {pizza.diameterCm} см</li>
            {pizza.weightGrams > 0 && <li>⚖ {pizza.weightGrams} г</li>}
            <li>🍕 1 шт.</li>
          </ul>
        </div>
      </Link>

      <div className="card-actions">
        <button className="ghost" onClick={() => toggleFavorite(pizza)}>
          {favorite ? '❤️ В избранном' : '🤍 В избранное'}
        </button>
        <button className={inCart > 0 ? 'in-cart' : ''} onClick={handleAdd}>
          {inCart > 0 ? `✓ В корзине · ${inCart}` : 'В корзину'}
        </button>
      </div>
    </article>
  );
}
