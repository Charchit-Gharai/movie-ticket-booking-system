import { useEffect, useState } from 'react';
import { getAllMovies } from '../api/movieApi';
import type { Movie } from '../types/movie.types';
import MovieCard from '../components/MovieCard';
import Loader from '../components/Loader';

export default function MovieListPage() {
  const [movies, setMovies] = useState<Movie[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchMovies = async () => {
      try {
        const response = await getAllMovies();
        if (response.success && response.data) {
          setMovies(response.data);
        } else {
          setError(response.message || 'Failed to load movies');
        }
      } catch (err: any) {
        setError(err?.response?.data?.message || 'Could not connect to server');
      } finally {
        setIsLoading(false);
      }
    };

    fetchMovies();
  }, []);

  return (
    <div className="container fade-in" style={{ paddingTop: 36, paddingBottom: 60 }}>
      <h1 style={{ fontSize: 28, fontWeight: 700, marginBottom: 6 }}>Now Showing</h1>
      <p style={{ color: 'var(--color-text-secondary)', fontSize: 14, marginBottom: 32 }}>
        Pick a movie and grab your seats
      </p>

      {isLoading && <Loader />}

      {!isLoading && error && (
        <div
          style={{
            background: 'var(--color-danger-soft)',
            color: 'var(--color-danger)',
            padding: '14px 18px',
            borderRadius: 'var(--radius-sm)',
            fontSize: 14,
          }}
        >
          {error}
        </div>
      )}

      {!isLoading && !error && movies.length === 0 && (
        <p style={{ color: 'var(--color-text-secondary)' }}>No movies available right now.</p>
      )}

      {!isLoading && !error && movies.length > 0 && (
        <div
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(auto-fill, minmax(200px, 1fr))',
            gap: 24,
          }}
        >
          {movies.map((movie) => (
            <MovieCard key={movie.id} movie={movie} />
          ))}
        </div>
      )}
    </div>
  );
}