import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { getAvailableSeats, createBooking } from '../api/bookingApi';
import { getShowById } from '../api/showApi';
import type { AvailableSeat } from '../types/booking.types';
import type { Show } from '../types/show.types';
import SeatGrid from '../components/SeatGrid';
import Loader from '../components/Loader';
import { formatShowDateTime } from '../utils/formatDate';

export default function SeatSelectionPage() {
  const { showId } = useParams<{ showId: string }>();
  const navigate = useNavigate();

  const [show, setShow] = useState<Show | null>(null);
  const [seats, setSeats] = useState<AvailableSeat[]>([]);
  const [selectedSeatIds, setSelectedSeatIds] = useState<number[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isBooking, setIsBooking] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchData = async () => {
      if (!showId) return;
      try {
        const [showRes, seatsRes] = await Promise.all([
          getShowById(Number(showId)),
          getAvailableSeats(Number(showId)),
        ]);

        if (showRes.success && showRes.data) setShow(showRes.data);
        if (seatsRes.success && seatsRes.data) setSeats(seatsRes.data);

        if (!showRes.success) setError(showRes.message);
      } catch (err: any) {
        setError(err?.response?.data?.message || 'Could not load seat map');
      } finally {
        setIsLoading(false);
      }
    };

    fetchData();
  }, [showId]);

  const toggleSeat = (seatId: number) => {
    setSelectedSeatIds((prev) =>
      prev.includes(seatId) ? prev.filter((id) => id !== seatId) : [...prev, seatId]
    );
  };

  const totalPrice = show ? selectedSeatIds.length * show.ticketPrice : 0;

  const handleConfirmBooking = async () => {
    if (!show || selectedSeatIds.length === 0) return;
    setError('');
    setIsBooking(true);

    try {
      const response = await createBooking({ showId: show.id, seatIds: selectedSeatIds });
      if (response.success && response.data) {
        navigate('/my-bookings', { state: { justBooked: true } });
      } else {
        setError(response.message || 'Booking failed');
      }
    } catch (err: any) {
      setError(err?.response?.data?.message || 'This seat may have just been taken — please refresh and try again');
      // Refresh seat availability so the user sees the current state
      if (showId) {
        const seatsRes = await getAvailableSeats(Number(showId));
        if (seatsRes.success && seatsRes.data) {
          setSeats(seatsRes.data);
          setSelectedSeatIds([]);
        }
      }
    } finally {
      setIsBooking(false);
    }
  };

  if (isLoading) return <Loader />;

  if (!show) {
    return (
      <div className="container" style={{ paddingTop: 60 }}>
        <p style={{ color: 'var(--color-danger)' }}>{error || 'Show not found'}</p>
      </div>
    );
  }

  return (
    <div className="container fade-in" style={{ paddingTop: 36, paddingBottom: 140 }}>
      <h1 style={{ fontSize: 24, fontWeight: 700, marginBottom: 4 }}>{show.movieTitle}</h1>
      <p style={{ color: 'var(--color-text-secondary)', fontSize: 14, marginBottom: 40 }}>
        {show.theatreName} · {show.screenName} · {formatShowDateTime(show.showDateTime)}
      </p>

      <div className="card" style={{ padding: '40px 24px' }}>
        <SeatGrid seats={seats} selectedSeatIds={selectedSeatIds} onToggleSeat={toggleSeat} />
      </div>

      {error && (
        <div
          style={{
            background: 'var(--color-danger-soft)',
            color: 'var(--color-danger)',
            padding: '14px 18px',
            borderRadius: 'var(--radius-sm)',
            fontSize: 14,
            marginTop: 24,
          }}
        >
          {error}
        </div>
      )}

      {/* Sticky bottom booking bar */}
      <div
        style={{
          position: 'fixed',
          bottom: 0,
          left: 0,
          right: 0,
          backgroundColor: 'var(--color-surface)',
          borderTop: '1px solid var(--color-border)',
          padding: '20px 0',
          transform: selectedSeatIds.length > 0 ? 'translateY(0)' : 'translateY(100%)',
          transition: 'transform var(--transition-base)',
        }}
      >
        <div
          className="container"
          style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}
        >
          <div>
            <p style={{ fontSize: 12, color: 'var(--color-text-secondary)', marginBottom: 2 }}>
              {selectedSeatIds.length} seat{selectedSeatIds.length !== 1 ? 's' : ''} selected
            </p>
            <p style={{ fontSize: 20, fontWeight: 700 }}>₹{totalPrice.toFixed(0)}</p>
          </div>

          <button
            className="btn btn-primary"
            onClick={handleConfirmBooking}
            disabled={isBooking || selectedSeatIds.length === 0}
            style={{ padding: '14px 32px' }}
          >
            {isBooking ? 'Confirming...' : 'Confirm Booking'}
          </button>
        </div>
      </div>
    </div>
  );
}