export default function PizzaFilters({ isVegetarian, minPrice, maxPrice, onChange }) {
  return (
    <div className="filters">
      <label>
        <input
          type="checkbox"
          checked={isVegetarian}
          onChange={(event) => onChange({ isVegetarian: event.target.checked })}
        />{' '}
        Только вегетарианские
      </label>
      <label>
        Цена от{' '}
        <input
          type="number"
          min="0"
          value={minPrice ?? ''}
          onChange={(event) => onChange({ minPrice: event.target.value })}
        />
      </label>
      <label>
        до{' '}
        <input
          type="number"
          min="0"
          value={maxPrice ?? ''}
          onChange={(event) => onChange({ maxPrice: event.target.value })}
        />
      </label>
    </div>
  );
}
