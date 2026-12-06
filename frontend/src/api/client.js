const API_BASE = '/api';

async function request(path, options = {}) {
  const response = await fetch(`${API_BASE}${path}`, {
    credentials: 'include',
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(options.headers || {}),
    },
  });

  const text = await response.text();
  let data = null;
  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    data = text || null;
  }

  if (!response.ok) {
    // Ошибки сервера приходят либо в JSON, либо HTML-страницей прокси (502, 504).
    const isHtml = typeof data === 'string' && data.trim().startsWith('<');
    const message =
      (data && typeof data === 'object' && data.message) ||
      (data && typeof data === 'object' && Array.isArray(data.errors) && data.errors.join('; ')) ||
      (!isHtml && typeof data === 'string' && data) ||
      (isHtml && `Сервер недоступен (код ${response.status}). Попробуйте обновить страницу позже.`) ||
      `Ошибка ${response.status}`;
    const error = new Error(message);
    error.status = response.status;
    error.data = data;
    throw error;
  }

  return data;
}

function buildQuery(params = {}) {
  const qs = new URLSearchParams();
  Object.entries(params).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      qs.append(key, value);
    }
  });
  const query = qs.toString();
  return query ? `?${query}` : '';
}

export const api = {
  // Меню (пиццы)
  getPizzas: (params = {}) => request(`/pizzas${buildQuery(params)}`),
  getPizza: (id) => request(`/pizzas/${id}`),
  createPizza: (data) => request('/pizzas', { method: 'POST', body: JSON.stringify(data) }),
  updatePizza: (id, data) => request(`/pizzas/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deletePizza: (id) => request(`/pizzas/${id}`, { method: 'DELETE' }),

  // Заказы
  getOrders: (params = {}) => request(`/orders${buildQuery(params)}`),
  createOrder: (data) => request('/orders', { method: 'POST', body: JSON.stringify(data) }),
  updateOrderStatus: (id, status) =>
    request(`/orders/${id}/status`, { method: 'PATCH', body: JSON.stringify({ status }) }),
  deleteOrder: (id) => request(`/orders/${id}`, { method: 'DELETE' }),

  // Аутентификация
  register: (data) => request('/auth/register', { method: 'POST', body: JSON.stringify(data) }),
  login: (data) => request('/auth/login', { method: 'POST', body: JSON.stringify(data) }),
  logout: () => request('/auth/logout', { method: 'POST' }),
  me: () => request('/auth/me'),

  // Настройки сайта
  getSettings: () => request('/settings'),
  updateSettings: (data) => request('/settings', { method: 'PUT', body: JSON.stringify(data) }),

  // Ингредиенты конструктора
  getIngredients: (params = {}) => request(`/ingredients${buildQuery(params)}`),
  createIngredient: (data) => request('/ingredients', { method: 'POST', body: JSON.stringify(data) }),
  updateIngredient: (id, data) =>
    request(`/ingredients/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deleteIngredient: (id) => request(`/ingredients/${id}`, { method: 'DELETE' }),

  // Акции
  getPromotions: (params = {}) => request(`/promotions${buildQuery(params)}`),
  createPromotion: (data) => request('/promotions', { method: 'POST', body: JSON.stringify(data) }),
  updatePromotion: (id, data) =>
    request(`/promotions/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deletePromotion: (id) => request(`/promotions/${id}`, { method: 'DELETE' }),

  // Загрузка картинки (файл) — возвращает { url }
  uploadImage: async (file) => {
    const form = new FormData();
    form.append('file', file);
    const response = await fetch(`${API_BASE}/uploads`, {
      method: 'POST',
      credentials: 'include',
      body: form,
    });
    const data = await response.json().catch(() => null);
    if (!response.ok) {
      throw new Error((data && data.message) || `Не удалось загрузить файл (${response.status})`);
    }
    return data;
  },

  // Подборки
  getPopular: (count = 4) => request(`/pizzas/popular?count=${count}`),
  getBestOfMonth: () => request('/pizzas/best-of-month'),
};
