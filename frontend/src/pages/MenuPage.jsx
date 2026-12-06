import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import SearchBar from '../components/SearchBar';
import PizzaFilters from '../components/PizzaFilters';
import PizzaList from '../components/PizzaList';
import { useFavorites } from '../context/FavoritesContext';
import { useCart } from '../context/CartContext';
import { useToast } from '../context/ToastContext';

export default function MenuPage() {
  const [pizzas, setPizzas] = useState([]);
  const [popular, setPopular] = useState([]);
  const [best, setBest] = useState(null);
  const [promotion, setPromotion] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [search, setSearch] = useState('');
  const [isVegetarian, setIsVegetarian] = useState(false);
  const [minPrice, setMinPrice] = useState('');
  const [maxPrice, setMaxPrice] = useState('');
  const [showFavorites, setShowFavorites] = useState(false);
  const { favorites } = useFavorites();
  const { addItem, countOf } = useCart();
  const { notify } = useToast();

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError('');

    Promise.all([
      api.getPizzas({ onlyAvailable: true, pageSize: 100 }),
      api.getPopular(4).catch(() => []),
      api.getBestOfMonth().catch(() => null),
      api.getPromotions({ onlyActive: true }).catch(() => []),
    ])
      .then(([menu, popularList, bestPizza, promotions]) => {
        if (cancelled) return;
        setPizzas(menu.items || []);
        setPopular(popularList || []);
        setBest(bestPizza || null);
        setPromotion((promotions || [])[0] || null);
      })
      .catch((err) => !cancelled && setError(err.message))
      .finally(() => !cancelled && setLoading(false));

    return () => {
      cancelled = true;
    };
  }, []);

  let filtered = pizzas;

  const term = search.trim().toLowerCase();
  if (term) {
    filtered = filtered.filter((pizza) =>
      `${pizza.name} ${pizza.description}`.toLowerCase().includes(term)
    );
  }

  if (isVegetarian) {
    filtered = filtered.filter((pizza) => pizza.isVegetarian);
  }

  if (minPrice !== '') {
    filtered = filtered.filter((pizza) => pizza.price >= Number(minPrice));
  }

  if (maxPrice !== '') {
    filtered = filtered.filter((pizza) => pizza.price <= Number(maxPrice));
  }

  if (showFavorites) {
    filtered = filtered.filter((pizza) => favorites.some((favorite) => favorite.id === pizza.id));
  }

  const handleFilterChange = ({ isVegetarian: vegetarian, minPrice: min, maxPrice: max }) => {
    if (vegetarian !== undefined) setIsVegetarian(vegetarian);
    if (min !== undefined) setMinPrice(min);
    if (max !== undefined) setMaxPrice(max);
  };

  return (
    <div>
      <h1>Меню</h1>

      {(best || promotion) && (
        <section className="hero">
          {best && best.pizza && (
            <article className="hero-card hero-best">
              <span className="hero-label">Пицца месяца</span>
              {best.pizza.imageUrl && (
                <img src={best.pizza.imageUrl} alt={best.pizza.name} className="hero-image" />
              )}
              <div className="hero-body">
                <h2>{best.pizza.name}</h2>
                <p>{best.pizza.description}</p>
                <p className="hero-meta">
                  Выбрана по выручке за месяц · продано {best.soldCount} шт.
                </p>
                <div className="hero-actions">
                  <strong>{best.pizza.price} ₽</strong>
                  <button
                    className={countOf(best.pizza.id) > 0 ? 'in-cart' : ''}
                    onClick={() => {
                      addItem(best.pizza);
                      notify(
                        countOf(best.pizza.id) > 0
                          ? `Ещё одна «${best.pizza.name}» — всего в корзине ${countOf(best.pizza.id) + 1}`
                          : `«${best.pizza.name}» добавлена в корзину`
                      );
                    }}
                  >
                    {countOf(best.pizza.id) > 0
                      ? `✓ В корзине · ${countOf(best.pizza.id)}`
                      : 'В корзину'}
                  </button>
                  <Link to={`/pizzas/${best.pizza.id}`}>Подробнее</Link>
                </div>
              </div>
            </article>
          )}

          {promotion && (
            <article className="hero-card hero-promo">
              <span className="hero-label">{promotion.badge || 'Акция'}</span>
              <h2>{promotion.title}</h2>
              <p>{promotion.description}</p>
              <Link to="/promotions">Все акции →</Link>
            </article>
          )}
        </section>
      )}

      {popular.length > 0 && (
        <section className="popular">
          <div className="section-head">
            <h2>Популярное</h2>
            <span className="hint">по продажам за последние 30 дней</span>
          </div>
          <div className="popular-row">
            {popular.map((item) => (
              <Link key={item.pizza.id} to={`/pizzas/${item.pizza.id}`} className="popular-card">
                {item.pizza.imageUrl && <img src={item.pizza.imageUrl} alt={item.pizza.name} />}
                <div>
                  <strong>{item.pizza.name}</strong>
                  <span>{item.pizza.price} ₽</span>
                  {item.soldCount > 0 && <span className="popular-sold">продано {item.soldCount}</span>}
                </div>
              </Link>
            ))}
          </div>
        </section>
      )}

      <div className="toolbar">
        <SearchBar value={search} onChange={setSearch} />
        <button onClick={() => setShowFavorites((value) => !value)}>
          {showFavorites ? 'Показать все' : 'Показать избранное'}
        </button>
      </div>
      <PizzaFilters
        isVegetarian={isVegetarian}
        minPrice={minPrice}
        maxPrice={maxPrice}
        onChange={handleFilterChange}
      />
      <PizzaList
        pizzas={filtered}
        loading={loading}
        error={error}
        emptyText="Пиццы не найдены."
      />
    </div>
  );
}
