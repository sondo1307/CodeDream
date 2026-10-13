"use client";

import { ReactNode } from "react";

export function Table({ head, children }: { head: ReactNode; children: ReactNode }) {
  return (
    <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
      <table className="w-full text-sm">
        <thead className="border-b border-slate-200 bg-slate-50 text-left text-xs uppercase tracking-wide text-slate-500">
          {head}
        </thead>
        <tbody className="divide-y divide-slate-100">{children}</tbody>
      </table>
    </div>
  );
}

export function Th({ children, className = "" }: { children?: ReactNode; className?: string }) {
  return <th className={`px-4 py-3 font-semibold ${className}`}>{children}</th>;
}

export function Td({ children, className = "" }: { children?: ReactNode; className?: string }) {
  return <td className={`px-4 py-3 text-slate-700 ${className}`}>{children}</td>;
}

export function Tr({ children, onClick }: { children: ReactNode; onClick?: () => void }) {
  return (
    <tr className={onClick ? "cursor-pointer hover:bg-slate-50" : ""} onClick={onClick}>
      {children}
    </tr>
  );
}

export function Pagination({
  trang,
  kichThuoc,
  tong,
  onChange,
}: {
  trang: number;
  kichThuoc: number;
  tong: number;
  onChange: (trang: number) => void;
}) {
  const soTrang = Math.max(1, Math.ceil(tong / kichThuoc));
  if (soTrang <= 1) return null;
  return (
    <div className="mt-4 flex items-center justify-between text-sm text-slate-500">
      <span>
        Tổng {tong} · Trang {trang}/{soTrang}
      </span>
      <div className="flex gap-2">
        <button
          disabled={trang <= 1}
          onClick={() => onChange(trang - 1)}
          className="rounded-lg border border-slate-300 px-3 py-1 disabled:opacity-40"
        >
          Trước
        </button>
        <button
          disabled={trang >= soTrang}
          onClick={() => onChange(trang + 1)}
          className="rounded-lg border border-slate-300 px-3 py-1 disabled:opacity-40"
        >
          Sau
        </button>
      </div>
    </div>
  );
}
