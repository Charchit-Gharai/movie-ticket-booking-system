import { useNavigate } from 'react-router-dom';
import type { Movie } from '../types/movie.types';

export default function MovieCard({ movie }: { movie: Movie }) {
  const navigate = useNavigate();

  return (
    <div
      className="card fade-in"
      onClick={() => navigate(`/movies/${movie.id}`)}
      style={{ cursor: 'pointer', overflow: 'hidden' }}
    >
      <div
        style={{
          width: '100%',
          aspectRatio: '2 / 3',
          backgroundColor: 'var(--color-surface-hover)',
          backgroundImage: movie.posterUrl ? `url(${movie.posterUrl})` : undefined,
          backgroundSize: 'cover',
          backgroundPosition: 'center',
          display: 'flex',
          alignItems: 'flex-end',
        }}
      >
        <div
          style={{
            width: '100%',
            padding: '28px 16px 10px',
            background: 'linear-gradient(to top, rgba(15,17,21,0.95), transparent)',
            display: 'flex',
            justifyContent: 'flex-end',
          }}
        >
          <span
            style={{
              fontSize: 12,
              fontWeight: 700,
              backgroundColor: 'rgba(0,0,0,0.5)',
              padding: '3px 8px',
              borderRadius: 6,
              color: '#facc15',
            }}
          >
            ★ {movie.rating.toFixed(1)}
          </span>
        </div>
      </div>

      <div style={{ padding: 16 }}>
        <h3
          style={{
            fontSize: 15,
            fontWeight: 600,
            marginBottom: 6,
            whiteSpace: 'nowrap',
            overflow: 'hidden',
            textOverflow: 'ellipsis',
          }}
        >
          {movie.title}
        </h3>
        <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap' }}>
          <span style={badgeStyle}>{movie.genre}</span>
          <span style={badgeStyle}>{movie.durationMinutes} min</span>
        </div>
      </div>
    </div>
  );
}

const badgeStyle: React.CSSProperties = {
  fontSize: 11,
  color: 'var(--color-text-secondary)',
  backgroundColor: 'var(--color-surface-hover)',
  padding: '3px 8px',
  borderRadius: 6,
};