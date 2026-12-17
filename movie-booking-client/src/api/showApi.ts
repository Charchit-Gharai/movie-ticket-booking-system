import axiosInstance from './axiosInstance';
import type { ApiResponse } from '../types/common.types';
import type { Show } from '../types/show.types';

export const getShowsByMovie = async (movieId: number): Promise<ApiResponse<Show[]>> => {
  const response = await axiosInstance.get<ApiResponse<Show[]>>(`/Shows/movie/${movieId}`);
  return response.data;
};

export const getShowById = async (id: number): Promise<ApiResponse<Show>> => {
  const response = await axiosInstance.get<ApiResponse<Show>>(`/Shows/${id}`);
  return response.data;
};