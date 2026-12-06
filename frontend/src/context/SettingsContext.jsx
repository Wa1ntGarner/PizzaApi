import { createContext, useContext, useEffect, useState } from 'react';
import { api } from '../api/client';

const SettingsContext = createContext(null);

const DEFAULTS = {
  phone: '+7 (495) 123-45-67',
  workingHours: 'Ежедневно с 10:00 до 23:00',
  address: 'Москва, ул. Пиццевая, 12',
  email: 'hello@pizzadash.ru',
  deliveryInfo: 'Доставка 149 ₽, бесплатно от 1000 ₽',
  instagram: '@pizzadash',
};

export function SettingsProvider({ children }) {
  const [settings, setSettings] = useState(DEFAULTS);
  const [loading, setLoading] = useState(true);

  const reload = () =>
    api
      .getSettings()
      .then((data) => setSettings({ ...DEFAULTS, ...data }))
      .catch(() => setSettings(DEFAULTS));

  useEffect(() => {
    reload().finally(() => setLoading(false));
  }, []);

  return (
    <SettingsContext.Provider value={{ settings, setSettings, reload, loading }}>
      {children}
    </SettingsContext.Provider>
  );
}

export function useSettings() {
  const context = useContext(SettingsContext);
  if (!context) {
    throw new Error('useSettings должен использоваться внутри SettingsProvider');
  }
  return context;
}
