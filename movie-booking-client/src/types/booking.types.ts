export interface AvailableSeat {
  seatId: number;
  seatNumber: string;
  row: string;
  type: string; // "Normal" | "Premium" | "Recliner"
  isBooked: boolean;
}

export interface CreateBookingPayload {
  showId: number;
  seatIds: number[];
}

export interface BookingResponse {
  id: number;
  movieTitle: string;
  theatreName: string;
  showDateTime: string;
  seatNumbers: string[];
  totalAmount: number;
  status: string;
  bookingDate: string;
}