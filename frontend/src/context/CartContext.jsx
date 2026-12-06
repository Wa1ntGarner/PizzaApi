import { createContext, useContext, useEffect, useState } from 'react';

const CartContext = createContext(null);
const STORAGE_KEY = 'pizza-cart';

export function CartProvider({ children }) {
  const [items, setItems] = useState(() => {
    try {
      return JSON.parse(localStorage.getItem(STORAGE_KEY)) || [];
    } catch {
      return [];
    }
  });

  useEffect(() => {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(items));
  }, [items]);

  const addItem = (pizza, quantity = 1) => {
    const key = `pizza-${pizza.id}`;
    setItems((prev) => {
      const existing = prev.find((item) => item.key === key);
      if (existing) {
        return prev.map((item) =>
          item.key === key ? { ...item, quantity: item.quantity + quantity } : item
        );
      }
      return [...prev, { key, pizzaId: pizza.id, name: pizza.name, price: pizza.price, quantity }];
    });
  };

  // Ключ своей пиццы: одинаковый набор ингредиентов на одной основе — одна позиция.
  const customKey = (pizzaId, ingredientIds) =>
    `custom-${pizzaId}-${[...ingredientIds].sort((a, b) => a - b).join('-')}`;

  // Сколько таких же своих пицц уже в корзине.
  const countCustom = (pizzaId, ingredientIds) => {
    const item = items.find((entry) => entry.key === customKey(pizzaId, ingredientIds));
    return item ? item.quantity : 0;
  };

  // Своя пицца из конструктора: цена уже посчитана с ингредиентами.
  const addCustom = ({ pizzaId, name, price, ingredientIds, imageUrl }) => {
    const key = customKey(pizzaId, ingredientIds);
    setItems((prev) => {
      const existing = prev.find((item) => item.key === key);
      if (existing) {
        return prev.map((item) =>
          item.key === key ? { ...item, quantity: item.quantity + 1 } : item
        );
      }
      return [
        ...prev,
        { key, pizzaId, name, price, ingredientIds, imageUrl, quantity: 1 },
      ];
    });
  };

  const removeItem = (key) => setItems((prev) => prev.filter((item) => item.key !== key));

  const updateQuantity = (key, quantity) =>
    setItems((prev) => prev.map((item) => (item.key === key ? { ...item, quantity } : item)));

  const clear = () => setItems([]);

  // сколько обычных пицц (не из конструктора) этого вида уже в корзине
  const countOf = (pizzaId) =>
    items
      .filter((item) => item.pizzaId === pizzaId && !item.ingredientIds)
      .reduce((sum, item) => sum + item.quantity, 0);

  const total = items.reduce((sum, item) => sum + item.price * item.quantity, 0);
  const count = items.reduce((sum, item) => sum + item.quantity, 0);

  return (
    <CartContext.Provider
      value={{ items, addItem, addCustom, countOf, countCustom, removeItem, updateQuantity, clear, total, count }}
    >
      {children}
    </CartContext.Provider>
  );
}

export function useCart() {
  const context = useContext(CartContext);
  if (!context) {
    throw new Error('useCart должен использоваться внутри CartProvider');
  }
  return context;
}
