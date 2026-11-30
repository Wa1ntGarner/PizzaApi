export default function SearchBar({ value, onChange }) {
  return (
    <input
      type="search"
      placeholder="Поиск по названию или описанию…"
      value={value}
      onChange={(event) => onChange(event.target.value)}
      className="search-bar"
    />
  );
}
