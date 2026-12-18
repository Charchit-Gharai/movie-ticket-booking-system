import type { AvailableSeat } from '../types/booking.types';

interface SeatGridProps {
  seats: AvailableSeat[];
  selectedSeatIds: number[];
  onToggleSeat: (seatId: number) => void;
}

export default function SeatGrid({ seats, selectedSeatIds, onToggleSeat }: SeatGridProps) {
  // Group seats by row (A, B, C...)
  const seatsByRow = seats.reduce<Record<string, AvailableSeat[]>>((acc, seat) => {
    if (!acc[seat.row]) acc[seat.row] = [];
    acc[seat.row].push(seat);
    return acc;
  }, {});

  const rows = Object.keys(seatsByRow).sort();

  return (
    <div>
      {/* Screen indicator */}
      <div style={{ display: 'flex', justifyContent: 'center', marginBottom: 40 }}>
        <div
          style={{
            width: '70%',
            height: 6,
            borderRadius: '50%',
            background: 'linear-gradient(to right, transparent, var(--color-accent), transparent)',
            boxShadow: '0 0 20px 2px var(--color-accent-soft)',
          }}
        />
      </div>
      <p
        style={{
          textAlign: 'center',
          fontSize: 12,
          color: 'var(--color-text-muted)',
          marginBottom: 32,
          letterSpacing: 2,
          textTransform: 'uppercase',
        }}
      >
        Screen this way
      </p>

      {/* Seat rows */}
      <div style={{ display: 'flex', flexDirection: 'column', gap: 10, alignItems: 'center' }}>
        {rows.map((row) => (
          <div key={row} style={{ display: 'flex', alignItems: 'center', gap: 14 }}>
            <span
              style={{
                width: 16,
                fontSize: 12,
                color: 'var(--color-text-muted)',
                fontWeight: 600,
              }}
            >
              {row}
            </span>
            <div style={{ display: 'flex', gap: 8 }}>
              {seatsByRow[row]
                .sort((a, b) => a.seatNumber.localeCompare(b.seatNumber, undefined, { numeric: true }))
                .map((seat) => {
                  const isSelected = selectedSeatIds.includes(seat.seatId);
                  return (
                    <button
                      key={seat.seatId}
                      disabled={seat.isBooked}
                      onClick={() => onToggleSeat(seat.seatId)}
                      title={`${seat.seatNumber} · ${seat.type}`}
                      style={{
                        width: 34,
                        height: 34,
                        borderRadius: 8,
                        fontSize: 11,
                        fontWeight: 600,
                        border: '1px solid',
                        transition: 'all var(--transition-fast)',
                        cursor: seat.isBooked ? 'not-allowed' : 'pointer',
                        ...getSeatStyle(seat.isBooked, isSelected),
                      }}
                    >
                      {seat.seatNumber.replace(seat.row, '')}
                    </button>
                  );
                })}
            </div>
          </div>
        ))}
      </div>

      {/* Legend */}
      <div style={{ display: 'flex', justifyContent: 'center', gap: 28, marginTop: 40 }}>
        <LegendItem style={getSeatStyle(false, false)} label="Available" />
        <LegendItem style={getSeatStyle(false, true)} label="Selected" />
        <LegendItem style={getSeatStyle(true, false)} label="Booked" />
      </div>
    </div>
  );
}

function getSeatStyle(isBooked: boolean, isSelected: boolean): React.CSSProperties {
  if (isBooked) {
    return {
      backgroundColor: 'var(--color-surface)',
      borderColor: 'var(--color-border)',
      color: 'var(--color-text-muted)',
      opacity: 0.4,
    };
  }
  if (isSelected) {
    return {
      backgroundColor: 'var(--color-accent)',
      borderColor: 'var(--color-accent)',
      color: 'white',
    };
  }
  return {
    backgroundColor: 'transparent',
    borderColor: 'var(--color-border)',
    color: 'var(--color-text-secondary)',
  };
}

function LegendItem({ style, label }: { style: React.CSSProperties; label: string }) {
  return (
    <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
      <div style={{ width: 18, height: 18, borderRadius: 5, border: '1px solid', ...style }} />
      <span style={{ fontSize: 12, color: 'var(--color-text-secondary)' }}>{label}</span>
    </div>
  );
}