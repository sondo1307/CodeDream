"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import { Spinner } from "@/components/ui";

export default function Home() {
  const router = useRouter();
  const { user, loading, trangChinh } = useAuth();
  useEffect(() => {
    if (loading) return;
    router.replace(user ? trangChinh() : "/login");
  }, [loading, user, router, trangChinh]);
  return <Spinner />;
}
