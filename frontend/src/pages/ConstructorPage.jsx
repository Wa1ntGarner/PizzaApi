import { useEffect, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import { useCart } from '../context/CartContext';

// Позиции ингредиентов на «пицце» в конструкторе (проценты от размера картинки).
const SPOTS = [
  [50, 32], [66, 42], [72, 58], [58, 68], [40, 70], [28, 58], [30, 42], [44, 50],
  [56, 40], [64, 52], [50, 60], [38, 36], [62, 66], [34, 50], [48, 24], [70, 30],
];

export default function ConstructorPage() {
  const [pizzas, setPizzas] = useState([]);
  const [ingredients, setIngredients] = useState([]);
  const [baseId, setBaseId] = useState('');
  const [selected, setSelected] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [message, setMessage] = useState('');
  const { addCustom } = useCart();

  useEffect(() => {
    let cancelled = false;

    Promise.all([
      api.getPizzas({ onlyAvailable: true, pageSize: 100 }),
      api.getIngredients({ onlyAvailable: true }),
    ])
      .then(([menu, list]) => {
        if (cancelled) return;
        const available = menu.items || [];
        setPizzas(available);
        setIngredients(list || []);
        if (available.length > 0) setBaseId(String(available[0].id));
      })
      .catch((err) => !cancelled && setError(err.message))
      .finally(() => !cancelled && setLoading(false));

    return () => {
      cancelled = true;
    };
  }, []);

  const base = pizzas.find((pizza) => String(pizza.id) === String(baseId));

  const groups = useMemo(() => {
    const map = new Map();
    for (const ingredient of ingredients) {
      if (!map.has(ingredient.category)) map.set(ingredient.category, []);
      map.get(ingredient.category).push(ingredient);
    }
    return [...map.entries()];
  }, [ingredients]);

  const toggle = (ingredient) => {
    setMessage('');
    setSelected((prev) =>
      prev.some((item) => item.id === ingredient.id)
        ? prev.filter((item) => item.id !== ingredient.id)
        : [...prev, ingredient]
    );
  };

  const ingredientsPrice = selected.reduce((sum, item) => sum + item.price, 0);
  const totalPrice = (base ? base.price : 0) + ingredientsPrice;

  const addToCart = () => {
    if (!base) return;
    const names = selected.map((item) => item.name);
    const name = names.length
      ? `Своя пицца на основе «${base.name}»: ${names.join(', ')}`
      : `Своя пицца на основе «${base.name}»`;

    addCustom({
      pizzaId: base.id,
      name,
      price: totalPrice,
      ingredientIds: selected.map((item) => item.id),
      imageUrl: base.imageUrl,
    });

    setMessage(`«${name}» добавлена в корзину за ${totalPrice} ₽`);
  };

  return (
    <div>
      <h1>Конструктор пиццы</h1>
      <p className="hint">
        Выберите основу и добавьте ингредиенты — цена пересчитывается сразу. В корзину попадёт
        ваша собственная пицца.
      </p>

      {error && <p className="error">Ошибка: {error}</p>}
      {loading && <p>Загрузка…</p>}

      {!loading && !error && (
        <div className="constructor">
          <section className="constructor-visual">
            <div className="constructor-canvas">
              {base?.imageUrl && (
                <img className="constructor-base" src={base.imageUrl} alt={base.name} />
              )}
              <div className="constructor-toppings">
                {selected.map((ingredient, index) => {
                  const [left, top] = SPOTS[index % SPOTS.length];
                  return (
                    <span
                      key={ingredient.id}
                      className="constructor-topping"
                      style={{ left: `${left}%`, top: `${top}%`, animationDelay: `${index * 30}ms` }}
                      title={`${ingredient.name} +${ingredient.price} ₽`}
                    >
                      {ingredient.emoji}
                    </span>
                  );
                })}
              </div>
            </div>

            <div className="constructor-summary">
              <div>
                <span>Основа</span>
                <strong>{base ? base.name : '—'}</strong>
              </div>
              <div>
                <span>Цена основы</span>
                <strong>{base ? base.price : 0} ₽</strong>
              </div>
              <div>
                <span>Ингредиенты ({selected.length})</span>
                <strong>+{ingredientsPrice} ₽</strong>
              </div>
              <div className="constructor-total">
                <span>Итого</span>
                <strong>{totalPrice} ₽</strong>
              </div>
              <button onClick={addToCart} disabled={!base}>
                В корзину
              </button>
              {message && <p className="success">{message}</p>}
            </div>
          </section>

          <section className="constructor-controls">
            <h3>Основа</h3>
            <div className="chips">
              {pizzas.map((pizza) => (
                <button
                  key={pizza.id}
                  className={`chip ${String(pizza.id) === String(baseId) ? 'chip-active' : ''}`}
                  onClick={() => setBaseId(String(pizza.id))}
                >
                  {pizza.name} · {pizza.price} ₽
                </button>
              ))}
            </div>

            {groups.map(([category, list]) => (
              <div key={category} className="ingredient-group">
                <h3>{category}</h3>
                <div className="chips">
                  {list.map((ingredient) => {
                    const active = selected.some((item) => item.id === ingredient.id);
                    return (
                      <button
                        key={ingredient.id}
                        className={`chip ${active ? 'chip-active' : ''}`}
                        onClick={() => toggle(ingredient)}
                      >
                        <span>{ingredient.emoji}</span> {ingredient.name}
                        <span className="chip-price">+{ingredient.price} ₽</span>
                      </button>
                    );
                  })}
                </div>
              </div>
            ))}

            <p className="hint">
              Не нашли нужную пиццу? <Link to="/">Вернитесь в меню</Link> или соберите свою.
            </p>
          </section>
        </div>
      )}
    </div>
  );
}
