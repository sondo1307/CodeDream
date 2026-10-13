"use client";

import { createContext, useContext, useEffect, useState, ReactNode } from "react";
import { api, setToken, clearToken, getToken } from "./api";
import { NguoiDung } from "./types";

interface AuthState {
  user: NguoiDung | null;
  loading: boolean;
  login: (taiKhoan: string, matKhau: string) => Promise<void>;
  logout: () => void;
  coQuyen: (module: string, action: string) => boolean;
  trangChinh: () => string;
}

const AuthContext = createContext<AuthState | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<NguoiDung | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const token = getToken();
    if (!token) {
      setLoading(false);
      return;
    }
    api
      .get<NguoiDung>("/auth/me")
      .then((r) => setUser(r.data ?? null))
      .catch(() => clearToken())
      .finally(() => setLoading(false));
  }, []);

  async function login(taiKhoan: string, matKhau: string) {
    const r = await api.post<{ access_token: string; user: NguoiDung }>("/auth/login", {
      tai_khoan: taiKhoan,
      mat_khau: matKhau,
    });
    if (r.data?.access_token) {
      setToken(r.data.access_token);
      setUser(r.data.user);
    }
  }

  function logout() {
    clearToken();
    setUser(null);
    window.location.href = "/login";
  }

  // Kiểm tra quyền theo mảng quyen "module:action" trên các vai trò.
  function coQuyen(module: string, action: string): boolean {
    if (!user?.vai_tros) return false;
    for (const vt of user.vai_tros) {
      for (const q of vt.quyen || []) {
        if (q === "*" || q === `${module}:manage` || q === `${module}:${action}`) return true;
      }
    }
    return false;
  }

  // Trang chủ phù hợp theo quyền (giáo viên không có dashboard → vào Lịch dạy).
  function trangChinh(): string {
    if (coQuyen("bao_cao", "view")) return "/dashboard";
    if (coQuyen("lop_lich", "view")) return "/lich";
    if (coQuyen("hoc_vien", "view")) return "/hoc-vien";
    if (coQuyen("hoc_phi", "view")) return "/hoc-phi";
    if (coQuyen("crm", "view")) return "/crm";
    return "/lich";
  }

  return (
    <AuthContext.Provider value={{ user, loading, login, logout, coQuyen, trangChinh }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthState {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth phải dùng trong AuthProvider");
  return ctx;
}
