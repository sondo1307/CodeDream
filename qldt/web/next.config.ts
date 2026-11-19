import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Tắt Cache Components / Partial Prefetching (PPR) của Next 16: đây là web
  // quản trị toàn client, bảo vệ bằng auth — không cần prerender từng phần,
  // và tránh lỗi prerender với các hook client (usePathname, useAuth).
  cacheComponents: false,
  partialPrefetching: false,
  turbopack: {
    rules: {
      "*.css": {
        loaders: ["@tailwindcss/turbopack"],
        as: "*.css",
      },
    },
  },
};

export default nextConfig;
