import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { getMovieById } from '../api/movieApi';
import { getShowsByMovie } from '../api/showApi';
import type { Movie } from '../types/movie.types';
import type { Show } from '../types/show.types';
import Loader from '../components/Loader';
import { formatShowDateTime } from '../utils/formatDate';

export default function MovieDetailsPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const [movie, setMovie] = useState<Movie | null>(null);
  const [shows, setShows] = useState<Show[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchData = async () => {
      if (!id) return;
      try {
        const [movieRes, showsRes] = await Promise.all([
          getMovieById(Number(id)),
          getShowsByMovie(Number(id)),
        ]);

        if (movieRes.success && movieRes.data) {
          setMovie(movieRes.data);
        } else {
          setError(movieRes.message || 'Movie not found');
        }

        if (showsRes.success && showsRes.data) {
          setShows(showsRes.data);
        }
      } catch (err: any) {
        setError(err?.response?.data?.message || 'Could not load movie details');
      } finally {
        setIsLoading(false);
      }
    };

    fetchData();
  }, [id]);

  if (isLoading) return <Loader />;

  if (error || !movie) {
    return (
      <div className="container" style={{ paddingTop: 60 }}>
        <p style={{ color: 'var(--color-danger)' }}>{error || 'Movie not found'}</p>
      </div>
    );
  }

  // Group shows by theatre name for cleaner display
  const showsByTheatre = shows.reduce<Record<string, Show[]>>((acc, show) => {
    if (!acc[show.theatreName]) acc[show.theatreName] = [];
    acc[show.theatreName].push(show);
    return acc;
  }, {});

  return (
    <div className="container fade-in" style={{ paddingTop: 36, paddingBottom: 60 }}>
      <div
        style={{
          display: 'grid',
          gridTemplateColumns: '280px 1fr',
          gap: 40,
          marginBottom: 48,
        }}
      >
        <div
          className="card"
          style={{
            aspectRatio: '2 / 3',
            backgroundImage: movie.posterUrl ? `url(${movie.posterUrl})` : undefined,
            backgroundSize: 'cover',
            backgroundPosition: 'center',
            backgroundColor: 'var(--color-surface-hover)',
          }}
        />

        <div>
          <h1 style={{ fontSize: 32, fontWeight: 700, marginBottom: 10 }}>{movie.title}</h1>

          <div style={{ display: 'flex', gap: 10, marginBottom: 18, flexWrap: 'wrap' }}>
            <span style={pillStyle}>★ {movie.rating.toFixed(1)}</span>
            <span style={pillStyle}>{movie.genre}</span>
            <span style={pillStyle}>{movie.language}</span>
            <span style={pillStyle}>{movie.durationMinutes} min</span>
          </div>

          <p style={{ color: 'var(--color-text-secondary)', lineHeight: 1.7, maxWidth: 640 }}>
            {movie.description}
          </p>
        </div>
      </div>

      <h2 style={{ fontSize: 20, fontWeight: 700, marginBottom: 20 }}>Showtimes</h2>

      {shows.length === 0 && (
        <p style={{ color: 'var(--color-text-secondary)' }}>No upcoming shows scheduled.</p>
      )}

      {Object.entries(showsByTheatre).map(([theatreName, theatreShows]) => (
        <div key={theatreName} className="card" style={{ padding: 20, marginBottom: 16 }}>
          <h3 style={{ fontSize: 16, fontWeight: 600, marginBottom: 14 }}>{theatreName}</h3>
          <div style={{ display: 'flex', gap: 12, flexWrap: 'wrap' }}>
            {theatreShows.map((show) => (
              <button
                key={show.id}
                className="btn btn-outline"
                onClick={() => navigate(`/shows/${show.id}/seats`)}
                style={{ flexDirection: 'column', alignItems: 'flex-start', padding: '10px 16px', gap: 2 }}
              >
                <span style={{ fontSize: 13, fontWeight: 600 }}>
                  {formatShowDateTime(show.showDateTime)}
                </span>
                <span style={{ fontSize: 12, color: 'var(--color-text-secondary)' }}>
                  {show.screenName} · ₹{show.ticketPrice.toFixed(0)}
                </span>
              </button>
            ))}
          </div>
        </div>
      ))}
    </div>
  );
}

const pillStyle: React.CSSProperties = {
  fontSize: 12,
  fontWeight: 600,
  color: 'var(--color-text-secondary)',
  backgroundColor: 'var(--color-surface-hover)',
  padding: '5px 12px',
  borderRadius: 20,
};