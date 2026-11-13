// Gợi ý code Python đầy đủ bằng Jedi (bộ gợi ý mà VS Code/Jupyter dùng), chạy trong trình duyệt qua Pyodide.
// Worker riêng, tách khỏi worker chạy bài, để gợi ý không phải chờ khi code của em đang chạy.
importScripts("https://cdn.jsdelivr.net/pyodide/v0.26.4/full/pyodide.js");

const PY = `
import jedi

def goi_y(code, dong, cot):
    try:
        ds = jedi.Script(code).complete(dong, cot)
    except Exception:
        return []
    kq = []
    for i, c in enumerate(ds[:200]):
        tai_lieu = ""
        if i < 25:   # lấy tài liệu cho vài mục đầu (tốn thời gian), mục sau lấy khi cần
            try:
                tai_lieu = c.docstring()[:800]
            except Exception:
                pass
        kq.append([c.name, c.type, c.description or "", tai_lieu])
    return kq

def tai_lieu(code, dong, cot, ten):
    try:
        for c in jedi.Script(code).complete(dong, cot):
            if c.name == ten:
                return c.docstring()[:1500]
    except Exception:
        pass
    return ""

def chu_ky(code, dong, cot):
    try:
        ds = jedi.Script(code).get_signatures(dong, cot)
    except Exception:
        return None
    if not ds:
        return None
    s = ds[0]
    try:
        doc = s.docstring(raw=True)[:800]
    except Exception:
        doc = ""
    return [s.to_string(), [p.to_string() for p in s.params], s.index if s.index is not None else 0, doc]

# Làm nóng: lần gọi đầu của Jedi chậm vì phải dựng bộ nhớ đệm.
goi_y("import math\\nmath.", 2, 5)
`;

let py;
const sanSang = (async () => {
  py = await loadPyodide();
  await py.loadPackage("jedi");
  py.runPython(PY);
  postMessage({ loai: "san-sang" });
})();

onmessage = async e => {
  const { id, viec, code, dong, cot, ten } = e.data;
  try {
    await sanSang;
    const ham = py.globals.get(viec === "chu-ky" ? "chu_ky" : viec === "tai-lieu" ? "tai_lieu" : "goi_y");
    const kq = viec === "tai-lieu" ? ham(code, dong, cot, ten) : ham(code, dong, cot);
    postMessage({ id, kq: kq?.toJs ? kq.toJs() : kq });
    kq?.destroy?.();
  } catch (err) {
    postMessage({ id, loi: String(err) });
  }
};
