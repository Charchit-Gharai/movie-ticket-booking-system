import { Link } from 'react-router-dom';

export default function NotFoundPage() {
  return (
    <div
      className="fade-in"
      style={{
        minHeight: '70vh',
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'center',
        textAlign: 'center',
        padding: 24,
      }}
    >
      <h1 style={{ fontSize: 64, fontWeight: 800, color: 'var(--color-accent)', marginBottom: 8 }}>
        404
      </h1>
      <p style={{ color: 'var(--color-text-secondary)', marginBottom: 24 }}>
        This page doesn't exist.
      </p>
      <Link to="/movies">
        <button className="btn btn-primary">Back to Movies</button>
      </Link>
    </div>
  );
}