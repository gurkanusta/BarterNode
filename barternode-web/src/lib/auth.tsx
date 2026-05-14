"use client";
import { createContext, useContext, useEffect, useState, ReactNode } from "react";
import api from "@/lib/api";
import type { User, LoginResponse } from "@/types";

interface AuthContextType {
  user: User | null;
  token: string | null;
  isLoading: boolean;
  login: (email: string, password: string) => Promise<void>;
  register: (firstName: string, lastName: string, email: string) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [token, setToken] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const saved = localStorage.getItem("barternode_token");
    if (saved) {
      setToken(saved);
      fetchUser(saved);
    } else {
      setIsLoading(false);
    }
  }, []);

  async function fetchUser(t: string) {
    try {
      localStorage.setItem("barternode_token", t);
      const { data } = await api.get("/api/auth/me");
      setUser(data);
    } catch {
      localStorage.removeItem("barternode_token");
      setToken(null);
    } finally {
      setIsLoading(false);
    }
  }

  async function login(email: string, password: string) {
    const { data } = await api.post<LoginResponse>("/api/auth/login", { email, password });
    localStorage.setItem("barternode_token", data.token);
    localStorage.setItem("barternode_user", JSON.stringify(data));
    setToken(data.token);
    await fetchUser(data.token);
  }

  async function register(firstName: string, lastName: string, email: string) {
    const { data } = await api.post<LoginResponse>("/api/auth/register", { firstName, lastName, email });
    localStorage.setItem("barternode_token", data.token);
    setToken(data.token);
    await fetchUser(data.token);
  }

  function logout() {
    localStorage.removeItem("barternode_token");
    localStorage.removeItem("barternode_user");
    setToken(null);
    setUser(null);
  }

  return (
    <AuthContext.Provider value={{ user, token, isLoading, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used within AuthProvider");
  return ctx;
}
