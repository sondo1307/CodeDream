import { defineConfig, globalIgnores } from "eslint/config";
import nextVitals from "eslint-config-next/core-web-vitals";
import nextTs from "eslint-config-next/typescript";

const eslintConfig = defineConfig([
  ...nextVitals,
  ...nextTs,
  // Override default ignores of eslint-config-next.
  globalIgnores([
    // Default ignores of eslint-config-next:
    ".next/**",
    "out/**",
    "build/**",
    "next-env.d.ts",
  ]),
  {
    rules: {
      // Mẫu tải dữ liệu trong useEffect (gọi setState khi fetch xong) là hợp lệ
      // cho dashboard; hạ về cảnh báo để không chặn build.
      "react-hooks/set-state-in-effect": "warn",
      // Chuyển hướng cứng khi hết phiên (401) là cố ý — reload sạch state.
      "@next/next/no-location-assign-relative-destination": "warn",
    },
  },
]);

export default eslintConfig;
