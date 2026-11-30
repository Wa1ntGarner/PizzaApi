import PizzaCard from './PizzaCard';

export default function PizzaList({ pizzas, loading, error, emptyText }) {
  if (loading) {
    return <p>Загрузка…</p>;
  }

  if (error) {
    return <p className="error">Ошибка: {error}</p>;
  }

  if (!pizzas || pizzas.length === 0) {
    return <p>{emptyText || 'Ничего не найдено.'}</p>;
  }

  return (
    <div className="grid">
      {pizzas.map((pizza) => (
        <PizzaCard key={pizza.id} pizza={pizza} />
      ))}
    </div>
  );
}
