import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Navbar() {
  const { isAuthenticated, user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav
      style={{
        position: 'sticky',
        top: 0,
        zIndex: 50,
        backdropFilter: 'blur(10px)',
        backgroundColor: 'rgba(15, 17, 21, 0.8)',
        borderBottom: '1px solid var(--color-border)',
      }}
    >
      <div
        className="container"
        style={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          height: 64,
        }}
      >
        <Link
          to="/movies"
          style={{ fontSize: 18, fontWeight: 700, display: 'flex', alignItems: 'center', gap: 8 }}
        >
          <span
            style={{
              width: 28,
              height: 28,
              borderRadius: 8,
              background: 'var(--color-accent)',
              display: 'inline-flex',
              alignItems: 'center',
              justifyContent: 'center',
              fontSize: 14,
            }}
          >
            🎬
          </span>
          CineBook
        </Link>

        <div style={{ display: 'flex', alignItems: 'center', gap: 20 }}>
          <Link
            to="/movies"
            style={{ fontSize: 14, color: 'var(--color-text-secondary)', transition: 'color var(--transition-fast)' }}
            onMouseEnter={(e) => (e.currentTarget.style.color = 'var(--color-text-primary)')}
            onMouseLeave={(e) => (e.currentTarget.style.color = 'var(--color-text-secondary)')}
          >
            Movies
          </Link>

          {isAuthenticated ? (
            <>
              <Link
                to="/my-bookings"
                style={{ fontSize: 14, color: 'var(--color-text-secondary)', transition: 'color var(--transition-fast)' }}
                onMouseEnter={(e) => (e.currentTarget.style.color = 'var(--color-text-primary)')}
                onMouseLeave={(e) => (e.currentTarget.style.color = 'var(--color-text-secondary)')}
              >
                My Bookings
              </Link>
              <span style={{ fontSize: 13, color: 'var(--color-text-muted)' }}>
                Hi, {user?.fullName.split(' ')[0]}
              </span>
              <button className="btn btn-outline" onClick={handleLogout} style={{ padding: '8px 16px' }}>
                Logout
              </button>
            </>
          ) : (
            <>
              <Link to="/login">
                <button className="btn btn-outline" style={{ padding: '8px 16px' }}>
                  Login
                </button>
              </Link>
              <Link to="/register">
                <button className="btn btn-primary" style={{ padding: '8px 16px' }}>
                  Sign Up
                </button>
              </Link>
            </>
          )}
        </div>
      </div>
    </nav>
  );
}