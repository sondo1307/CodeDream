// Trình soạn code dùng Monaco (lõi soạn thảo của VS Code): tô màu giống VS Code (Dark+ / Light+ theo nền web),
// gợi ý hàm có sẵn của từng ngôn ngữ (goi-y-ham.js). Không tải được Monaco thì dùng ô nhập thường.
import { dangKyGoiY, khoiDongJedi } from "./goi-y-ham.js";
import { dangKyGoiYSql } from "./goi-y-sql.js";

const BAN = "0.52.2";
const GOC = `https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/${BAN}/min`;

// id ngôn ngữ của web → id ngôn ngữ của Monaco
export const NGON_NGU_MONACO = { python: "python", cpp: "cpp", c: "c", java: "java", javascript: "javascript", csharp: "csharp", go: "go", sql: "sql" };

function taiMonaco() {
  if (window.monaco) return Promise.resolve(window.monaco);
  return new Promise((xong, loi) => {
    // Worker của Monaco nằm trên CDN (khác nguồn): chạy qua một worker nhỏ dạng data: để nạp từ CDN.
    window.MonacoEnvironment = {
      getWorkerUrl: () => `data:text/javascript;charset=utf-8,${encodeURIComponent(
        `self.MonacoEnvironment={baseUrl:"${GOC}/"};importScripts("${GOC}/vs/base/worker/workerMain.js");`)}`,
    };
    const s = document.createElement("script");
    s.src = `${GOC}/vs/loader.min.js`;
    s.onerror = () => loi(new Error("Không tải được Monaco"));
    s.onload = () => {
      window.require.config({ paths: { vs: `${GOC}/vs` } });
      window.require(["vs/editor/editor.main"], () => xong(window.monaco), loi);
    };
    document.head.append(s);
    setTimeout(() => loi(new Error("Tải Monaco quá lâu")), 15000);
  });
}

const laNenToi = () => (document.documentElement.dataset.theme ?? (matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light")) === "dark";

/**
 * Tạo trình soạn trong phần tử `vung`. Trả về đối tượng có getValue, setValue, setOption("mode", idNgonNgu),
 * refresh, on("change", fn) — cùng cách dùng như trước để bai.js không phải đổi nhiều.
 */
export async function taoTrinhSoan(vung, { value, ngonNgu, chiDoc = false }) {
  let monaco;
  try { monaco = await taiMonaco(); }
  catch {
    const ta = Object.assign(document.createElement("textarea"), { className: "code", spellcheck: false, value, readOnly: chiDoc });
    vung.append(ta);
    const nghe = [];
    ta.oninput = () => nghe.forEach(f => f());
    return { getValue: () => ta.value, setValue: v => { ta.value = v; }, setOption() { }, refresh() { }, on: (_, f) => nghe.push(f), focus: () => ta.focus() };
  }
  dangKyGoiY(monaco);
  dangKyGoiYSql(monaco);
  if (ngonNgu === "python" && !chiDoc) khoiDongJedi();

  const ed = monaco.editor.create(vung, {
    value, language: NGON_NGU_MONACO[ngonNgu] ?? "plaintext", readOnly: chiDoc,
    theme: laNenToi() ? "vs-dark" : "vs",
    automaticLayout: true, minimap: { enabled: false }, scrollBeyondLastLine: false,
    fontFamily: '"JetBrains Mono", ui-monospace, SFMono-Regular, Menlo, monospace', fontSize: 14.5, lineHeight: 22,
    tabSize: 4, insertSpaces: true, detectIndentation: false,
    bracketPairColorization: { enabled: true }, guides: { bracketPairs: true, indentation: true },
    quickSuggestions: { other: true, comments: false, strings: false }, suggestOnTriggerCharacters: true,
    wordBasedSuggestions: "currentDocument", parameterHints: { enabled: true },
    suggest: { showWords: true, preview: true, snippetsPreventQuickSuggestions: false },
    padding: { top: 10 }, renderLineHighlight: "all", smoothScrolling: true, fixedOverflowWidgets: true,
    "semanticHighlighting.enabled": true,
  });

  const doiNen = () => monaco.editor.setTheme(laNenToi() ? "vs-dark" : "vs");
  addEventListener("doi-giao-dien", doiNen);
  matchMedia("(prefers-color-scheme: dark)").addEventListener("change", doiNen);

  return {
    monaco, ed,
    getValue: () => ed.getValue(),
    setValue: v => ed.setValue(v ?? ""),
    setOption: (ten, gt) => {
      if (ten !== "mode") return;
      monaco.editor.setModelLanguage(ed.getModel(), NGON_NGU_MONACO[gt] ?? "plaintext");
      if (gt === "python") khoiDongJedi();
    },
    refresh: () => ed.layout(),
    on: (ten, f) => { if (ten === "change") ed.onDidChangeModelContent(() => f()); },
    focus: () => ed.focus(),
  };
}
