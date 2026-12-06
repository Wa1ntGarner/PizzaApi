import { useEffect, useRef, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import { useAuth } from '../context/AuthContext';
import { useSettings } from '../context/SettingsContext';
import PizzaForm from '../components/PizzaForm';

const STATUSES = ['New', 'Cooking', 'Delivering', 'Completed', 'Cancelled'];

const STATUS_LABELS = {
  New: 'Новый',
  Cooking: 'Готовится',
  Delivering: 'В доставке',
  Completed: 'Доставлен',
  Cancelled: 'Отменён',
};

const TABS = [
  { id: 'pizzas', label: 'Пиццы' },
  { id: 'orders', label: 'Заказы' },
  { id: 'images', label: 'Изображения' },
  { id: 'ingredients', label: 'Ингредиенты' },
  { id: 'promotions', label: 'Акции' },
  { id: 'settings', label: 'Настройки' },
];

const EMPTY_INGREDIENT = {
  name: '',
  price: 50,
  emoji: '🍕',
  category: 'Прочее',
  isAvailable: true,
  sortOrder: 0,
};

const EMPTY_PROMOTION = {
  title: '',
  description: '',
  badge: '',
  discountPercent: 0,
  imageUrl: '',
  sortOrder: 0,
  isActive: true,
  endsAt: '',
};

export default function AdminPage() {
  const { user } = useAuth();
  const { settings, setSettings } = useSettings();
  const [tab, setTab] = useState('pizzas');

  const [pizzas, setPizzas] = useState([]);
  const [orders, setOrders] = useState([]);
  const [ingredients, setIngredients] = useState([]);
  const [promotions, setPromotions] = useState([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [editing, setEditing] = useState(null);
  const [showPizzaForm, setShowPizzaForm] = useState(false);
  const formRef = useRef(null);

  const [ingredientForm, setIngredientForm] = useState(null);
  const [promotionForm, setPromotionForm] = useState(null);
  const [settingsForm, setSettingsForm] = useState(settings);
  const [tabMessage, setTabMessage] = useState('');
  const [imageDrafts, setImageDrafts] = useState({});
  const [uploadingId, setUploadingId] = useState(null);

  const loadPizzas = () => {
    setLoading(true);
    setError('');
    api
      .getPizzas({ onlyAvailable: false, pageSize: 100 })
      .then((data) => setPizzas(data.items || []))
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  };

  const loadOrders = () =>
    api
      .getOrders({ pageSize: 100 })
      .then((data) => setOrders(data.items || []))
      .catch((err) => setError(err.message));

  const loadIngredients = () =>
    api
      .getIngredients({ onlyAvailable: false })
      .then((data) => setIngredients(data || []))
      .catch((err) => setError(err.message));

  const loadPromotions = () =>
    api
      .getPromotions({ onlyActive: false })
      .then((data) => setPromotions(data || []))
      .catch((err) => setError(err.message));

  useEffect(() => {
    loadPizzas();
    loadOrders();
    loadIngredients();
    loadPromotions();
  }, []);

  useEffect(() => {
    setSettingsForm(settings);
  }, [settings]);

  if (!user) {
    return (
      <div>
        <h1>Админ-панель</h1>
        <p>
          Требуется вход. <Link to="/login">Войти</Link>
        </p>
      </div>
    );
  }

  if (!user.roles?.includes('Admin')) {
    return (
      <div>
        <h1>Админ-панель</h1>
        <p>Раздел доступен только администратору. Войдите под учётной записью администратора.</p>
      </div>
    );
  }

  // ---- пиццы ----
  const startEdit = (pizza) => {
    setEditing(pizza);
    setShowPizzaForm(true);
    setTimeout(() => formRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' }), 50);
  };

  const handleDeletePizza = async (id) => {
    if (!window.confirm('Удалить пиццу?')) return;
    try {
      await api.deletePizza(id);
      loadPizzas();
    } catch (err) {
      window.alert(err.message);
    }
  };

  const handlePizzaSaved = () => {
    setEditing(null);
    setShowPizzaForm(false);
    loadPizzas();
  };

  // ---- заказы ----
  const changeStatus = async (orderId, status) => {
    try {
      await api.updateOrderStatus(orderId, status);
      loadOrders();
    } catch (err) {
      window.alert(err.message);
    }
  };

  const handleDeleteOrder = async (id) => {
    if (!window.confirm('Удалить заказ?')) return;
    try {
      await api.deleteOrder(id);
      loadOrders();
    } catch (err) {
      window.alert(err.message);
    }
  };

  // ---- изображения ----
  const savePizzaImage = async (pizza, imageUrl) => {
    try {
      await api.updatePizza(pizza.id, {
        name: pizza.name,
        description: pizza.description,
        price: pizza.price,
        diameterCm: pizza.diameterCm,
        isVegetarian: pizza.isVegetarian,
        isAvailable: pizza.isAvailable,
        imageUrl,
        weightGrams: pizza.weightGrams || 500,
        isSpicy: pizza.isSpicy || false,
      });
      setImageDrafts((prev) => {
        const next = { ...prev };
        delete next[pizza.id];
        return next;
      });
      setTabMessage(`Картинка «${pizza.name}» обновлена`);
      loadPizzas();
    } catch (err) {
      window.alert(err.message);
    }
  };

  const uploadPizzaImage = async (pizza, file) => {
    if (!file) return;
    setUploadingId(pizza.id);
    try {
      const result = await api.uploadImage(file);
      await savePizzaImage(pizza, result.url);
    } catch (err) {
      window.alert(err.message);
    } finally {
      setUploadingId(null);
    }
  };

  // ---- ингредиенты ----
  const saveIngredient = async (event) => {
    event.preventDefault();
    try {
      const payload = { ...ingredientForm, price: Number(ingredientForm.price) };
      if (ingredientForm.id) {
        await api.updateIngredient(ingredientForm.id, payload);
      } else {
        await api.createIngredient(payload);
      }
      setIngredientForm(null);
      setTabMessage('Ингредиент сохранён');
      loadIngredients();
    } catch (err) {
      window.alert(err.message);
    }
  };

  const deleteIngredient = async (id) => {
    if (!window.confirm('Удалить ингредиент?')) return;
    try {
      await api.deleteIngredient(id);
      loadIngredients();
    } catch (err) {
      window.alert(err.message);
    }
  };

  // ---- акции ----
  const savePromotion = async (event) => {
    event.preventDefault();
    try {
      const payload = {
        ...promotionForm,
        discountPercent: Number(promotionForm.discountPercent),
        sortOrder: Number(promotionForm.sortOrder),
        endsAt: promotionForm.endsAt || null,
      };
      if (promotionForm.id) {
        await api.updatePromotion(promotionForm.id, payload);
      } else {
        await api.createPromotion(payload);
      }
      setPromotionForm(null);
      setTabMessage('Акция сохранена');
      loadPromotions();
    } catch (err) {
      window.alert(err.message);
    }
  };

  const deletePromotion = async (id) => {
    if (!window.confirm('Удалить акцию?')) return;
    try {
      await api.deletePromotion(id);
      loadPromotions();
    } catch (err) {
      window.alert(err.message);
    }
  };

  // ---- настройки ----
  const saveSettings = async (event) => {
    event.preventDefault();
    try {
      const saved = await api.updateSettings(settingsForm);
      setSettings({ ...settings, ...saved });
      setTabMessage('Настройки сохранены — они сразу видны в шапке и подвале сайта');
    } catch (err) {
      window.alert(err.message);
    }
  };

  const updateSettingsField = (field) => (event) =>
    setSettingsForm({ ...settingsForm, [field]: event.target.value });

  return (
    <div>
      <h1>Админ-панель</h1>

      <div className="tabs">
        {TABS.map((item) => (
          <button
            key={item.id}
            className={`tab ${tab === item.id ? 'tab-active' : ''}`}
            onClick={() => {
              setTab(item.id);
              setTabMessage('');
            }}
          >
            {item.label}
          </button>
        ))}
      </div>

      {error && <p className="error">Ошибка: {error}</p>}
      {tabMessage && <p className="success">{tabMessage}</p>}

      {tab === 'pizzas' && (
        <section>
          <div className="section-head">
            <h2>Пиццы</h2>
            <button
              onClick={() => {
                setEditing(null);
                setShowPizzaForm(true);
                setTimeout(
                  () => formRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' }),
                  50
                );
              }}
            >
              Добавить пиццу
            </button>
          </div>

          {loading && <p>Загрузка…</p>}

          {!loading && (
            <table className="table">
              <thead>
                <tr>
                  <th>Id</th>
                  <th>Название</th>
                  <th>Цена</th>
                  <th>Доступна</th>
                  <th>Действия</th>
                </tr>
              </thead>
              <tbody>
                {pizzas.map((pizza) => (
                  <tr key={pizza.id}>
                    <td>{pizza.id}</td>
                    <td>{pizza.name}</td>
                    <td>{pizza.price} ₽</td>
                    <td>{pizza.isAvailable ? 'Да' : 'Нет'}</td>
                    <td className="row-actions">
                      <button onClick={() => startEdit(pizza)}>Изменить</button>
                      <button onClick={() => handleDeletePizza(pizza.id)}>Удалить</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}

          <div ref={formRef} id="pizza-form" className="anchor-target">
            {showPizzaForm && (
              <PizzaForm
                pizza={editing}
                onSaved={handlePizzaSaved}
                onCancel={() => {
                  setEditing(null);
                  setShowPizzaForm(false);
                }}
              />
            )}
          </div>
        </section>
      )}

      {tab === 'orders' && (
        <section>
          <h2>Заказы</h2>
          <table className="table">
            <thead>
              <tr>
                <th>№</th>
                <th>Клиент</th>
                <th>Сумма</th>
                <th>Статус</th>
                <th>Создан</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              {orders.map((order) => (
                <tr key={order.id}>
                  <td>{order.id}</td>
                  <td>
                    {order.customerName}
                    <div className="muted">{order.customerPhone}</div>
                    {order.items?.some((item) => item.customName) && (
                      <div className="muted">
                        {order.items
                          .filter((item) => item.customName)
                          .map((item) => item.customName)
                          .join('; ')}
                      </div>
                    )}
                  </td>
                  <td>{order.totalPrice} ₽</td>
                  <td>
                    <select
                      value={order.status}
                      onChange={(event) => changeStatus(order.id, event.target.value)}
                    >
                      {STATUSES.map((status) => (
                        <option key={status} value={status}>
                          {STATUS_LABELS[status]}
                        </option>
                      ))}
                    </select>
                  </td>
                  <td>{new Date(order.createdAt).toLocaleString('ru-RU')}</td>
                  <td className="row-actions">
                    <button onClick={() => handleDeleteOrder(order.id)}>Удалить</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      )}

      {tab === 'ingredients' && (
        <section>
          <div className="section-head">
            <h2>Ингредиенты конструктора</h2>
            <button onClick={() => setIngredientForm({ ...EMPTY_INGREDIENT })}>
              Добавить ингредиент
            </button>
          </div>

          {ingredientForm && (
            <form className="form card-form" onSubmit={saveIngredient}>
              <h3>{ingredientForm.id ? 'Изменить ингредиент' : 'Новый ингредиент'}</h3>
              <input
                placeholder="Название"
                value={ingredientForm.name}
                onChange={(event) =>
                  setIngredientForm({ ...ingredientForm, name: event.target.value })
                }
                required
              />
              <input
                type="number"
                placeholder="Цена, ₽"
                min="0"
                value={ingredientForm.price}
                onChange={(event) =>
                  setIngredientForm({ ...ingredientForm, price: event.target.value })
                }
                required
              />
              <input
                placeholder="Значок (эмодзи)"
                value={ingredientForm.emoji}
                onChange={(event) =>
                  setIngredientForm({ ...ingredientForm, emoji: event.target.value })
                }
              />
              <input
                placeholder="Категория"
                value={ingredientForm.category}
                onChange={(event) =>
                  setIngredientForm({ ...ingredientForm, category: event.target.value })
                }
              />
              <label>
                <input
                  type="checkbox"
                  checked={ingredientForm.isAvailable}
                  onChange={(event) =>
                    setIngredientForm({ ...ingredientForm, isAvailable: event.target.checked })
                  }
                />{' '}
                Доступен в конструкторе
              </label>
              <div className="row-actions">
                <button type="submit">Сохранить</button>
                <button type="button" onClick={() => setIngredientForm(null)}>
                  Отмена
                </button>
              </div>
            </form>
          )}

          <table className="table">
            <thead>
              <tr>
                <th></th>
                <th>Название</th>
                <th>Цена</th>
                <th>Категория</th>
                <th>Доступен</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              {ingredients.map((ingredient) => (
                <tr key={ingredient.id}>
                  <td>{ingredient.emoji}</td>
                  <td>{ingredient.name}</td>
                  <td>{ingredient.price} ₽</td>
                  <td>{ingredient.category}</td>
                  <td>{ingredient.isAvailable ? 'Да' : 'Нет'}</td>
                  <td className="row-actions">
                    <button onClick={() => setIngredientForm({ ...ingredient })}>Изменить</button>
                    <button onClick={() => deleteIngredient(ingredient.id)}>Удалить</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>
      )}

      {tab === 'promotions' && (
        <section>
          <div className="section-head">
            <h2>Акции</h2>
            <button onClick={() => setPromotionForm({ ...EMPTY_PROMOTION })}>Добавить акцию</button>
          </div>

          {promotionForm && (
            <form className="form card-form" onSubmit={savePromotion}>
              <h3>{promotionForm.id ? 'Изменить акцию' : 'Новая акция'}</h3>
              <input
                placeholder="Название"
                value={promotionForm.title}
                onChange={(event) =>
                  setPromotionForm({ ...promotionForm, title: event.target.value })
                }
                required
              />
              <input
                placeholder="Описание"
                value={promotionForm.description}
                onChange={(event) =>
                  setPromotionForm({ ...promotionForm, description: event.target.value })
                }
              />
              <input
                placeholder="Метка (например, Выгодно)"
                value={promotionForm.badge || ''}
                onChange={(event) =>
                  setPromotionForm({ ...promotionForm, badge: event.target.value })
                }
              />
              <input
                type="number"
                placeholder="Скидка, %"
                min="0"
                max="90"
                value={promotionForm.discountPercent}
                onChange={(event) =>
                  setPromotionForm({ ...promotionForm, discountPercent: event.target.value })
                }
              />
              <input
                type="date"
                value={promotionForm.endsAt ? String(promotionForm.endsAt).slice(0, 10) : ''}
                onChange={(event) =>
                  setPromotionForm({ ...promotionForm, endsAt: event.target.value })
                }
              />
              <label>
                <input
                  type="checkbox"
                  checked={promotionForm.isActive}
                  onChange={(event) =>
                    setPromotionForm({ ...promotionForm, isActive: event.target.checked })
                  }
                />{' '}
                Акция действует
              </label>
              <div className="row-actions">
                <button type="submit">Сохранить</button>
                <button type="button" onClick={() => setPromotionForm(null)}>
                  Отмена
                </button>
              </div>
            </form>
          )}

          <div className="promo-grid">
            {promotions.map((promotion) => (
              <article key={promotion.id} className="promo-card">
                {promotion.badge && <span className="promo-badge">{promotion.badge}</span>}
                <h3>{promotion.title}</h3>
                <p>{promotion.description}</p>
                <p className="muted">
                  {promotion.discountPercent > 0 ? `Скидка ${promotion.discountPercent} % · ` : ''}
                  {promotion.isActive ? 'Активна' : 'Выключена'}
                </p>
                <div className="row-actions">
                  <button onClick={() => setPromotionForm({ ...promotion })}>Изменить</button>
                  <button onClick={() => deletePromotion(promotion.id)}>Удалить</button>
                </div>
              </article>
            ))}
          </div>
        </section>
      )}

      {tab === 'images' && (
        <section>
          <h2>Изображения пицц</h2>
          <p className="hint">
            Можно загрузить свой файл (JPG, PNG, WEBP, SVG до 5 МБ) или вставить ссылку на картинку.
            Изменения сразу видны в меню.
          </p>

          <div className="image-grid">
            {pizzas.map((pizza) => {
              const draft = imageDrafts[pizza.id] ?? pizza.imageUrl ?? '';
              return (
                <article key={pizza.id} className="image-card">
                  <div className="image-preview">
                    <img src={pizza.imageUrl || '/images/pizza.svg'} alt={pizza.name} />
                    {uploadingId === pizza.id && <span className="image-loading">Загрузка…</span>}
                  </div>
                  <h3>{pizza.name}</h3>

                  <label className="upload-button">
                    {uploadingId === pizza.id ? 'Загружаем…' : 'Загрузить файл'}
                    <input
                      type="file"
                      accept="image/*"
                      disabled={uploadingId === pizza.id}
                      onChange={(event) => uploadPizzaImage(pizza, event.target.files?.[0])}
                    />
                  </label>

                  <div className="image-url-row">
                    <input
                      placeholder="https://… или /images/pizza.svg"
                      value={draft}
                      onChange={(event) =>
                        setImageDrafts((prev) => ({ ...prev, [pizza.id]: event.target.value }))
                      }
                    />
                    <button onClick={() => savePizzaImage(pizza, draft)}>Сохранить</button>
                  </div>
                </article>
              );
            })}
          </div>
        </section>
      )}

      {tab === 'settings' && (
        <section>
          <h2>Настройки сайта</h2>
          <p className="hint">
            Эти данные показываются в шапке и подвале: телефон, часы работы, адрес, доставка и
            соцсеть.
          </p>
          <form className="form card-form" onSubmit={saveSettings}>
            <input
              placeholder="Телефон"
              value={settingsForm.phone}
              onChange={updateSettingsField('phone')}
              required
            />
            <input
              placeholder="Часы работы"
              value={settingsForm.workingHours}
              onChange={updateSettingsField('workingHours')}
              required
            />
            <input
              placeholder="Адрес"
              value={settingsForm.address}
              onChange={updateSettingsField('address')}
            />
            <input
              placeholder="Email"
              value={settingsForm.email}
              onChange={updateSettingsField('email')}
            />
            <input
              placeholder="Условия доставки"
              value={settingsForm.deliveryInfo}
              onChange={updateSettingsField('deliveryInfo')}
            />
            <input
              placeholder="Соцсеть"
              value={settingsForm.instagram}
              onChange={updateSettingsField('instagram')}
            />
            <button type="submit">Сохранить настройки</button>
          </form>
        </section>
      )}
    </div>
  );
}
