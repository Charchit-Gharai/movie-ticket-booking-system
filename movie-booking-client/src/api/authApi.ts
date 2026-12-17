import axiosInstance from './axiosInstance';
import type { ApiResponse } from '../types/common.types';
import type { AuthResponse, LoginPayload, RegisterPayload } from '../types/auth.types';

export const registerUser = async (payload: RegisterPayload): Promise<ApiResponse<AuthResponse>> => {
  const response = await axiosInstance.post<ApiResponse<AuthResponse>>('/Auth/register', payload);
  return response.data;
};

export const loginUser = async (payload: LoginPayload): Promise<ApiResponse<AuthResponse>> => {
  const response = await axiosInstance.post<ApiResponse<AuthResponse>>('/Auth/login', payload);
  return response.data;
};