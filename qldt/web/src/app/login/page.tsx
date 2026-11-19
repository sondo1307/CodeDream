"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import { Button, Input } from "@/components/ui";
import { ApiError } from "@/lib/api";

// Tài khoản test cho nhân viên dùng web (phụ huynh/học sinh dùng app, không vào web).
const TAI_KHOAN_TEST: { nhan: string; tk: string; mk: string; mau: string }[] = [
  { nhan: "Admin", tk: "admin", mk: "admin123", mau: "bg-slate-700 hover:bg-slate-800" },
  { nhan: "Quản lý", tk: "quanly", mk: "123456", mau: "bg-indigo-600 hover:bg-indigo-700" },
  { nhan: "Sale", tk: "sale", mk: "123456", mau: "bg-emerald-600 hover:bg-emerald-700" },
  { nhan: "Lễ tân / KT", tk: "letan", mk: "123456", mau: "bg-amber-600 hover:bg-amber-700" },
  { nhan: "Giáo viên", tk: "giaovien", mk: "123456", mau: "bg-sky-600 hover:bg-sky-700" },
];

export default function LoginPage() {
  const { login, trangChinh } = useAuth();
  const router = useRouter();
  const [taiKhoan, setTaiKhoan] = useState("");
  const [matKhau, setMatKhau] = useState("");
  const [loi, setLoi] = useState("");
  const [dangXuLy, setDangXuLy] = useState(false);
  const [dangTest, setDangTest] = useState("");

  async function dangNhap(tk: string, mk: string) {
    setLoi("");
    try {
      await login(tk, mk);
      router.push(trangChinh());
    } catch (err) {
      setLoi(err instanceof ApiError ? err.message : "Đăng nhập thất bại");
      throw err;
    }
  }

  async function onSubmit(e: React.FormEvent) {
    e.preventDefault();
    setDangXuLy(true);
    try {
      await dangNhap(taiKhoan, matKhau);
    } catch {
      // lỗi đã hiển thị
    } finally {
      setDangXuLy(false);
    }
  }

  async function dangNhapNhanh(tk: string, mk: string) {
    setDangTest(tk);
    setTaiKhoan(tk);
    setMatKhau(mk);
    try {
      await dangNhap(tk, mk);
    } catch {
      // lỗi đã hiển thị
    } finally {
      setDangTest("");
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center bg-gradient-to-br from-brand-deep via-brand-dark to-brand p-4">
      <div className="w-full max-w-sm rounded-2xl bg-white p-8 shadow-2xl">
        <div className="mb-6 text-center">
          <div className="mx-auto mb-3 flex h-14 w-14 items-center justify-center rounded-2xl bg-gradient-to-br from-accent-pink to-accent-cyan text-xl font-black text-white shadow-lg">
            &lt;/&gt;
          </div>
          <h1 className="text-xl font-bold text-slate-800">Code Dream</h1>
          <p className="text-sm text-slate-500">Hệ thống Quản lý Đào tạo</p>
        </div>

        <form onSubmit={onSubmit} className="space-y-4">
          <Input
            label="Số điện thoại / Email / Tài khoản"
            value={taiKhoan}
            onChange={(e) => setTaiKhoan(e.target.value)}
            placeholder="admin"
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

        <div className="mt-6">
          <div className="mb-2 flex items-center gap-2 text-xs text-slate-400">
            <span className="h-px flex-1 bg-slate-200" />
            Đăng nhập nhanh (test)
            <span className="h-px flex-1 bg-slate-200" />
          </div>
          <div className="grid grid-cols-3 gap-2">
            {TAI_KHOAN_TEST.map((a) => (
              <button
                key={a.tk}
                type="button"
                onClick={() => dangNhapNhanh(a.tk, a.mk)}
                disabled={!!dangTest}
                title={`${a.tk} / ${a.mk}`}
                className={`rounded-lg px-2 py-2 text-xs font-medium text-white transition disabled:opacity-50 ${a.mau}`}
              >
                {dangTest === a.tk ? "..." : a.nhan}
              </button>
            ))}
          </div>
          <p className="mt-2 text-center text-[11px] text-slate-400">Bấm để đăng nhập ngay với vai trò tương ứng.</p>
        </div>
      </div>
    </div>
  );
}
