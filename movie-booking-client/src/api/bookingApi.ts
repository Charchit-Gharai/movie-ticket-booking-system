import axiosInstance from './axiosInstance';
import type { ApiResponse } from '../types/common.types';
import type { AvailableSeat, BookingResponse, CreateBookingPayload } from '../types/booking.types';

export const getAvailableSeats = async (showId: number): Promise<ApiResponse<AvailableSeat[]>> => {
  const response = await axiosInstance.get<ApiResponse<AvailableSeat[]>>(`/Bookings/available-seats/${showId}`);
  return response.data;
};

export const createBooking = async (payload: CreateBookingPayload): Promise<ApiResponse<BookingResponse>> => {
  const response = await axiosInstance.post<ApiResponse<BookingResponse>>('/Bookings', payload);
  return response.data;
};

export const getMyBookings = async (): Promise<ApiResponse<BookingResponse[]>> => {
  const response = await axiosInstance.get<ApiResponse<BookingResponse[]>>('/Bookings/my-bookings');
  return response.data;
};

export const cancelBooking = async (id: number): Promise<ApiResponse<object>> => {
  const response = await axiosInstance.delete<ApiResponse<object>>(`/Bookings/${id}`);
  return response.data;
};