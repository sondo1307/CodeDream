import type { Metadata } from "next";
import { Be_Vietnam_Pro } from "next/font/google";
import "./globals.css";
import { AuthProvider } from "@/lib/auth";

// Font gần với Mona Sans của codedream.edu.vn, hỗ trợ tiếng Việt tốt.
const beVietnam = Be_Vietnam_Pro({
  subsets: ["latin", "vietnamese"],
  weight: ["400", "500", "600", "700", "800"],
  variable: "--font-bevn",
  display: "swap",
});

export const metadata: Metadata = {
  title: "Code Dream — Quản lý Đào tạo",
  description: "Hệ thống quản lý đào tạo trung tâm tin học Code Dream",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="vi" className={beVietnam.variable}>
      <body>
        <AuthProvider>{children}</AuthProvider>
      </body>
    </html>
  );
}
