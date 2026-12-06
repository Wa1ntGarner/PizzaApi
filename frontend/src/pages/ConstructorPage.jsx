import { useEffect, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import { useCart } from '../context/CartContext';
import { useToast } from '../context/ToastContext';

// На пицце показываем по пять кусочков каждого ингредиента.
const PIECES_PER_INGREDIENT = 7;

// В конструкторе всегда рисуем иллюстрацию, а не фотографию из меню.
const ART = {
  'Маргарита': 'margarita',
  'Пепперони': 'pepperoni',
  'Четыре сыра': 'cheese',
  'Мясная': 'meat',
  'Гавайская': 'hawaiian',
  'Овощная': 'veggie',
  'Дьябло': 'diablo',
  'Барбекю': 'bbq',
  'Цезарь': 'cheese',
  'Грибная': 'mushroom',
  'Морская': 'sea',
  'Пепперони XL': 'pepperoni-xl',
  'Кальцоне': 'calzone',
};

const artFor = (pizza) =>
  pizza && ART[pizza.name] ? `/images/${ART[pizza.name]}.svg` : '/images/pizza.svg';

// Кусочки раскладываются по эллипсу внутри бортика: 19 % по ширине и 25 % по высоте.
// Так начинка гарантированно не выходит за борт пиццы.
const TOPPING_RX = 19;
const TOPPING_RY = 25;

function pieceSpots(ingredientIndex) {
  const spots = [];
  for (let piece = 0; piece < PIECES_PER_INGREDIENT; piece += 1) {
    // золотой угол разносит кусочки по всей пицце, а не в одну точку
    const seed = ingredientIndex * 53 + piece * 7 + 3;
    const angle = (seed * 137.508 * Math.PI) / 180;
    const scale = 0.35 + ((seed * 29) % 65) / 100;
    spots.push([
      50 + TOPPING_RX * scale * Math.cos(angle),
      50 + TOPPING_RY * scale * Math.sin(angle),
    ]);
  }
  return spots;
}

export default function ConstructorPage() {
  const [pizzas, setPizzas] = useState([]);
  const [ingredients, setIngredients] = useState([]);
  const [baseId, setBaseId] = useState('');
  const [selected, setSelected] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const { addCustom, countCustom } = useCart();
  const { notify } = useToast();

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
    setSelected((prev) =>
      prev.some((item) => item.id === ingredient.id)
        ? prev.filter((item) => item.id !== ingredient.id)
        : [...prev, ingredient]
    );
  };

  const ingredientsPrice = selected.reduce((sum, item) => sum + item.price, 0);
  const totalPrice = (base ? base.price : 0) + ingredientsPrice;
  const ingredientIds = selected.map((item) => item.id);
  const inCart = base ? countCustom(base.id, ingredientIds) : 0;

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
      imageUrl: artFor(base),
    });

    notify(
      inCart > 0
        ? `Ещё одна такая пицца — всего в корзине ${inCart + 1}, ${totalPrice} ₽`
        : `Своя пицца добавлена в корзину за ${totalPrice} ₽`
    );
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
              {base && (
                <img className="constructor-base" src={artFor(base)} alt={base.name} />
              )}
              <div className="constructor-boundary" aria-hidden="true" />
              <div className="constructor-toppings">
                {selected.flatMap((ingredient, ingredientIndex) =>
                  pieceSpots(ingredientIndex).map(([left, top], pieceIndex) => (
                    <span
                      key={`${ingredient.id}-${pieceIndex}`}
                      className="constructor-topping"
                      style={{
                        left: `${left}%`,
                        top: `${top}%`,
                        animationDelay: `${ingredientIndex * 40 + pieceIndex * 45}ms`,
                      }}
                      title={`${ingredient.name} +${ingredient.price} ₽`}
                    >
                      {ingredient.emoji}
                    </span>
                  ))
                )}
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
              <button
                className={inCart > 0 ? 'in-cart' : ''}
                onClick={addToCart}
                disabled={!base}
              >
                {inCart > 0 ? `✓ В корзине · ${inCart}` : 'В корзину'}
              </button>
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
