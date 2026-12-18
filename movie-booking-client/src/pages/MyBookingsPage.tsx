import { useEffect, useState } from 'react';
import { useLocation } from 'react-router-dom';
import { getMyBookings, cancelBooking } from '../api/bookingApi';
import type { BookingResponse } from '../types/booking.types';
import Loader from '../components/Loader';
import { formatShowDateTime, formatDateOnly } from '../utils/formatDate';

export default function MyBookingsPage() {
  const location = useLocation();
  const [bookings, setBookings] = useState<BookingResponse[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');
  const [cancellingId, setCancellingId] = useState<number | null>(null);
  const [successMessage, setSuccessMessage] = useState('');

  const justBooked = (location.state as { justBooked?: boolean })?.justBooked;

  const fetchBookings = async () => {
    try {
      const response = await getMyBookings();
      if (response.success && response.data) {
        setBookings(response.data);
      } else {
        setError(response.message || 'Failed to load bookings');
      }
    } catch (err: any) {
      setError(err?.response?.data?.message || 'Could not load your bookings');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    fetchBookings();
    if (justBooked) {
      setSuccessMessage('🎉 Booking confirmed! Your tickets are below.');
      window.history.replaceState({}, document.title); // clear the nav state so refresh doesn't re-show it
      setTimeout(() => setSuccessMessage(''), 5000);
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const handleCancel = async (bookingId: number) => {
    setCancellingId(bookingId);
    try {
      const response = await cancelBooking(bookingId);
      if (response.success) {
        setBookings((prev) =>
          prev.map((b) => (b.id === bookingId ? { ...b, status: 'Cancelled' } : b))
        );
      }
    } catch (err: any) {
      setError(err?.response?.data?.message || 'Failed to cancel booking');
    } finally {
      setCancellingId(null);
    }
  };

  if (isLoading) return <Loader />;

  return (
    <div className="container fade-in" style={{ paddingTop: 36, paddingBottom: 60 }}>
      <h1 style={{ fontSize: 28, fontWeight: 700, marginBottom: 6 }}>My Bookings</h1>
      <p style={{ color: 'var(--color-text-secondary)', fontSize: 14, marginBottom: 28 }}>
        All your past and upcoming tickets
      </p>

      {successMessage && (
        <div
          style={{
            background: 'rgba(34, 197, 94, 0.12)',
            color: 'var(--color-success)',
            padding: '14px 18px',
            borderRadius: 'var(--radius-sm)',
            fontSize: 14,
            marginBottom: 24,
          }}
        >
          {successMessage}
        </div>
      )}

      {error && (
        <div
          style={{
            background: 'var(--color-danger-soft)',
            color: 'var(--color-danger)',
            padding: '14px 18px',
            borderRadius: 'var(--radius-sm)',
            fontSize: 14,
            marginBottom: 24,
          }}
        >
          {error}
        </div>
      )}

      {bookings.length === 0 && !error && (
        <div className="card" style={{ padding: 40, textAlign: 'center' }}>
          <p style={{ color: 'var(--color-text-secondary)' }}>
            You haven't booked any tickets yet.
          </p>
        </div>
      )}

      <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
        {bookings.map((booking) => (
          <div
            key={booking.id}
            className="card"
            style={{
              padding: 24,
              display: 'grid',
              gridTemplateColumns: '1fr auto',
              gap: 16,
              opacity: booking.status === 'Cancelled' ? 0.5 : 1,
              transition: 'opacity var(--transition-base)',
            }}
          >
            <div>
              <div style={{ display: 'flex', alignItems: 'center', gap: 10, marginBottom: 8 }}>
                <h3 style={{ fontSize: 17, fontWeight: 700 }}>{booking.movieTitle}</h3>
                <StatusBadge status={booking.status} />
              </div>

              <p style={{ fontSize: 13, color: 'var(--color-text-secondary)', marginBottom: 4 }}>
                {booking.theatreName} · {formatShowDateTime(booking.showDateTime)}
              </p>

              <div style={{ display: 'flex', gap: 8, marginTop: 10, flexWrap: 'wrap' }}>
                {booking.seatNumbers.map((seat) => (
                  <span
                    key={seat}
                    style={{
                      fontSize: 12,
                      fontWeight: 600,
                      backgroundColor: 'var(--color-surface-hover)',
                      padding: '4px 10px',
                      borderRadius: 6,
                    }}
                  >
                    {seat}
                  </span>
                ))}
              </div>

              <p style={{ fontSize: 11, color: 'var(--color-text-muted)', marginTop: 10 }}>
                Booked on {formatDateOnly(booking.bookingDate)}
              </p>
            </div>

            <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'flex-end', justifyContent: 'space-between' }}>
              <p style={{ fontSize: 18, fontWeight: 700 }}>₹{booking.totalAmount.toFixed(0)}</p>

              {booking.status === 'Confirmed' && (
                <button
                  className="btn btn-danger"
                  onClick={() => handleCancel(booking.id)}
                  disabled={cancellingId === booking.id}
                  style={{ padding: '8px 16px', fontSize: 13 }}
                >
                  {cancellingId === booking.id ? 'Cancelling...' : 'Cancel'}
                </button>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

function StatusBadge({ status }: { status: string }) {
  const isConfirmed = status === 'Confirmed';
  return (
    <span
      style={{
        fontSize: 11,
        fontWeight: 700,
        padding: '3px 10px',
        borderRadius: 20,
        backgroundColor: isConfirmed ? 'rgba(34, 197, 94, 0.12)' : 'var(--color-danger-soft)',
        color: isConfirmed ? 'var(--color-success)' : 'var(--color-danger)',
      }}
    >
      {status}
    </span>
  );
}