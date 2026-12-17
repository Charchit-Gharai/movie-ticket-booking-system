import axiosInstance from './axiosInstance';
import type { ApiResponse } from '../types/common.types';
import type { Movie } from '../types/movie.types';

export const getAllMovies = async (): Promise<ApiResponse<Movie[]>> => {
  const response = await axiosInstance.get<ApiResponse<Movie[]>>('/Movies');
  return response.data;
};

export const getMovieById = async (id: number): Promise<ApiResponse<Movie>> => {
  const response = await axiosInstance.get<ApiResponse<Movie>>(`/Movies/${id}`);
  return response.data;
};