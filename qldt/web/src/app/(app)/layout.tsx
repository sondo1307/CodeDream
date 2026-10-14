"use client";

import { ReactNode, useEffect, useState } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import { Spinner } from "@/components/ui";

interface NavItem {
  href: string;
  label: string;
  icon: string;
  module?: string;
  roles?: string[]; // nếu đặt: chỉ hiện cho các vai trò này
}

const NAV: NavItem[] = [
  { href: "/dashboard", label: "Tổng quan", icon: "📊", module: "bao_cao" },
  { href: "/hoc-vien", label: "Học viên", icon: "🎓", module: "hoc_vien" },
  { href: "/khoa-hoc", label: "Khóa học", icon: "📚", module: "lop_lich" },
  { href: "/lop-hoc", label: "Lớp học", icon: "🏫", module: "lop_lich" },
  { href: "/lich", label: "Lịch dạy", icon: "🗓️", module: "lop_lich" },
  { href: "/giao-vien", label: "Giáo viên", icon: "👨‍🏫", roles: ["admin", "quan_ly"] },
  { href: "/tai-chinh", label: "Chi & Thu", icon: "💰", roles: ["admin"] },
  { href: "/phan-hoi-luong", label: "Phản hồi lương", icon: "📨", roles: ["admin", "quan_ly"] },
  { href: "/hoc-phi", label: "Học phí & công nợ", icon: "💰", roles: ["quan_ly"] },
  { href: "/crm", label: "CRM & Sale", icon: "📞", module: "crm" },
  { href: "/luong-cua-toi", label: "Lương của tôi", icon: "🧾", roles: ["giao_vien", "sale"] },
  { href: "/noi-quy", label: "Nội quy & Quy trình", icon: "📋" },
];

export default function AppLayout({ children }: { children: ReactNode }) {
  const { user, loading, logout, coQuyen } = useAuth();
  const router = useRouter();
  const pathname = usePathname();
  const [moMenu, setMoMenu] = useState(false);

  useEffect(() => {
    if (!loading && !user) router.replace("/login");
  }, [loading, user, router]);

  if (loading) return <Spinner />;
  if (!user) return null;

  const roles = (user.vai_tros || []).map((v) => v.ma);
  const menu = NAV.filter((n) => {
    if (n.roles) return n.roles.some((r) => roles.includes(r));
    return !n.module || coQuyen(n.module, "view");
  });

  return (
    <div className="flex min-h-screen">
      {/* Sidebar */}
      <aside
        className={`fixed inset-y-0 left-0 z-40 w-64 transform bg-brand-dark text-white transition-transform lg:static lg:translate-x-0 ${
          moMenu ? "translate-x-0" : "-translate-x-full"
        }`}
      >
        <div className="flex h-16 items-center gap-2.5 border-b border-white/10 px-5">
          <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-gradient-to-br from-accent-pink to-accent-cyan text-sm font-black text-white shadow-lg">
            &lt;/&gt;
          </div>
          <div>
            <div className="text-sm font-bold text-white">Code Dream</div>
            <div className="text-xs text-white/50">Quản lý đào tạo</div>
          </div>
        </div>
        <nav className="space-y-1 p-3">
          {menu.map((item) => {
            const active = pathname === item.href || pathname.startsWith(item.href + "/");
            return (
              <Link
                key={item.href}
                href={item.href}
                onClick={() => setMoMenu(false)}
                className={`flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium transition ${
                  active ? "bg-white/15 text-white shadow-sm" : "text-white/70 hover:bg-white/10 hover:text-white"
                }`}
              >
                <span className="text-base">{item.icon}</span>
                {item.label}
              </Link>
            );
          })}
        </nav>
      </aside>

      {moMenu && <div className="fixed inset-0 z-30 bg-black/30 lg:hidden" onClick={() => setMoMenu(false)} />}

      {/* Main */}
      <div className="flex min-w-0 flex-1 flex-col">
        <header className="flex h-16 items-center justify-between border-b border-slate-200 bg-white px-4 lg:px-6">
          <button onClick={() => setMoMenu(true)} className="rounded-md p-2 text-slate-500 hover:bg-slate-100 lg:hidden">
            ☰
          </button>
          <div className="flex-1" />
          <div className="flex items-center gap-3">
            <div className="text-right">
              <div className="text-sm font-medium text-slate-700">{user.ho_ten}</div>
              <div className="text-xs text-slate-400">{user.vai_tros?.map((v) => v.ten).join(", ")}</div>
            </div>
            <button
              onClick={logout}
              className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm text-slate-600 hover:bg-slate-50"
            >
              Đăng xuất
            </button>
          </div>
        </header>
        <main className="flex-1 overflow-x-hidden p-4 lg:p-6">{children}</main>
      </div>
    </div>
  );
}
