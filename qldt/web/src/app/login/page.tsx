"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import { Button, Input } from "@/components/ui";
import { ApiError } from "@/lib/api";

export default function LoginPage() {
  const { login, trangChinh } = useAuth();
  const router = useRouter();
  const [taiKhoan, setTaiKhoan] = useState("");
  const [matKhau, setMatKhau] = useState("");
  const [loi, setLoi] = useState("");
  const [dangXuLy, setDangXuLy] = useState(false);

  async function onSubmit(e: React.FormEvent) {
    e.preventDefault();
    setLoi("");
    setDangXuLy(true);
    try {
      await login(taiKhoan, matKhau);
      router.push(trangChinh());
    } catch (err) {
      setLoi(err instanceof ApiError ? err.message : "Đăng nhập thất bại");
    } finally {
      setDangXuLy(false);
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center bg-gradient-to-br from-blue-50 to-slate-100 p-4">
      <div className="w-full max-w-sm rounded-2xl bg-white p-8 shadow-xl">
        <div className="mb-6 text-center">
          <div className="mx-auto mb-3 flex h-14 w-14 items-center justify-center rounded-2xl bg-brand text-2xl font-bold text-white">
            CD
          </div>
          <h1 className="text-xl font-bold text-slate-800">Code Dream</h1>
          <p className="text-sm text-slate-500">Hệ thống Quản lý Đào tạo</p>
        </div>

        <form onSubmit={onSubmit} className="space-y-4">
          <Input
            label="Số điện thoại / Email"
            value={taiKhoan}
            onChange={(e) => setTaiKhoan(e.target.value)}
            placeholder="0900000000"
            autoFocus
            required
          />
          <Input
            label="Mật khẩu"
            type="password"
            value={matKhau}
            onChange={(e) => setMatKhau(e.target.value)}
            placeholder="••••••"
            required
          />
          {loi && <p className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600">{loi}</p>}
          <Button type="submit" disabled={dangXuLy} className="w-full">
            {dangXuLy ? "Đang đăng nhập..." : "Đăng nhập"}
          </Button>
        </form>
      </div>
    </div>
  );
}
