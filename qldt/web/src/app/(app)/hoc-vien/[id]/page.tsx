"use client";

import { useParams } from "next/navigation";
import Link from "next/link";
import HocVienDetail from "@/components/HocVienDetail";

// Trang chi tiết truy cập trực tiếp qua URL. Trong danh sách, chi tiết hiển thị
// bằng popup khi nhấp đúp (xem hoc-vien/page.tsx).
export default function HocVienChiTietPage() {
  const { id } = useParams<{ id: string }>();
  return (
    <div>
      <Link href="/hoc-vien" className="mb-3 inline-block text-sm text-brand hover:underline">
        ← Danh sách học viên
      </Link>
      <HocVienDetail id={id} />
    </div>
  );
}
