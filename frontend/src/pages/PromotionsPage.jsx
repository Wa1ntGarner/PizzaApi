import { useEffect, useState } from 'react';
import { api } from '../api/client';

export default function PromotionsPage() {
  const [promotions, setPromotions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let cancelled = false;

    api
      .getPromotions({ onlyActive: true })
      .then((data) => !cancelled && setPromotions(data || []))
      .catch((err) => !cancelled && setError(err.message))
      .finally(() => !cancelled && setLoading(false));

    return () => {
      cancelled = true;
    };
  }, []);

  return (
    <div>
      <h1>Акции</h1>
      {loading && <p>Загрузка…</p>}
      {error && <p className="error">Ошибка: {error}</p>}
      {!loading && !error && promotions.length === 0 && <p>Сейчас акций нет — заходите позже.</p>}

      <div className="promo-grid">
        {promotions.map((promotion) => (
          <article key={promotion.id} className="promo-card">
            {promotion.badge && <span className="promo-badge">{promotion.badge}</span>}
            {promotion.discountPercent > 0 && (
              <span className="promo-discount">−{promotion.discountPercent} %</span>
            )}
            <h3>{promotion.title}</h3>
            <p>{promotion.description}</p>
            {promotion.endsAt && (
              <p className="promo-until">
                Действует до {new Date(promotion.endsAt).toLocaleDateString('ru-RU')}
              </p>
            )}
          </article>
        ))}
      </div>
    </div>
  );
}
