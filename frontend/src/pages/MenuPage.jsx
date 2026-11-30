import { useEffect, useState } from 'react';
import { api } from '../api/client';
import SearchBar from '../components/SearchBar';
import PizzaFilters from '../components/PizzaFilters';
import PizzaList from '../components/PizzaList';
import { useFavorites } from '../context/FavoritesContext';

export default function MenuPage() {
  const [pizzas, setPizzas] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [search, setSearch] = useState('');
  const [isVegetarian, setIsVegetarian] = useState(false);
  const [minPrice, setMinPrice] = useState('');
  const [maxPrice, setMaxPrice] = useState('');
  const [showFavorites, setShowFavorites] = useState(false);
  const { favorites } = useFavorites();

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError('');

    api
      .getPizzas({ onlyAvailable: true, pageSize: 100 })
      .then((data) => {
        if (!cancelled) setPizzas(data.items || []);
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
