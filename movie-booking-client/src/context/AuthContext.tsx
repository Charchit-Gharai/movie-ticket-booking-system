import { createContext, useContext, useState, useEffect, type ReactNode } from 'react';
import { loginUser, registerUser } from '../api/authApi';
import type { LoginPayload, RegisterPayload } from '../types/auth.types';

interface AuthUser {
  email: string;
  fullName: string;
}

interface AuthContextType {
  user: AuthUser | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (payload: LoginPayload) => Promise<void>;
  register: (payload: RegisterPayload) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const storedUser = localStorage.getItem('user');
    const storedToken = localStorage.getItem('token');
    if (storedUser && storedToken) {
      setUser(JSON.parse(storedUser));
    }
    setIsLoading(false);
  }, []);

  const login = async (payload: LoginPayload) => {
    const response = await loginUser(payload);
    if (!response.success || !response.data) {
      throw new Error(response.message || 'Login failed');
    }

    const { token, email, fullName } = response.data;
    const authUser: AuthUser = { email, fullName };

    localStorage.setItem('token', token);
    localStorage.setItem('user', JSON.stringify(authUser));
    setUser(authUser);
  };

  const register = async (payload: RegisterPayload) => {
    const response = await registerUser(payload);
    if (!response.success || !response.data) {
      throw new Error(response.message || 'Registration failed');
    }

    const { token, email, fullName } = response.data;
    const authUser: AuthUser = { email, fullName };

    localStorage.setItem('token', token);
    localStorage.setItem('user', JSON.stringify(authUser));
    setUser(authUser);
  };

  const logout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{ user, isAuthenticated: !!user, isLoading, login, register, logout }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}