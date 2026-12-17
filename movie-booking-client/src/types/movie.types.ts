export interface Movie {
  id: number;
  title: string;
  description: string;
  genre: string;
  language: string;
  durationMinutes: number;
  posterUrl: string;
  releaseDate: string;
  rating: number;
}

export interface CreateMoviePayload {
  title: string;
  description: string;
  genre: string;
  language: string;
  durationMinutes: number;
  posterUrl: string;
  releaseDate: string;
}