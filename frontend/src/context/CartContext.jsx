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
    setItems((prev) => {
      const existing = prev.find((item) => item.pizzaId === pizza.id);
      if (existing) {
        return prev.map((item) =>
          item.pizzaId === pizza.id ? { ...item, quantity: item.quantity + quantity } : item
        );
      }
      return [
        ...prev,
        { pizzaId: pizza.id, name: pizza.name, price: pizza.price, quantity },
      ];
    });
  };

  const removeItem = (pizzaId) => setItems((prev) => prev.filter((item) => item.pizzaId !== pizzaId));

  const updateQuantity = (pizzaId, quantity) =>
    setItems((prev) =>
      prev.map((item) => (item.pizzaId === pizzaId ? { ...item, quantity } : item))
    );

  const clear = () => setItems([]);

  const total = items.reduce((sum, item) => sum + item.price * item.quantity, 0);
  const count = items.reduce((sum, item) => sum + item.quantity, 0);

  return (
    <CartContext.Provider
      value={{ items, addItem, removeItem, updateQuantity, clear, total, count }}
    >
      {children}
    </CartContext.Provider>
  );
}

export function useCart() {
  return useContext(CartContext);
}
