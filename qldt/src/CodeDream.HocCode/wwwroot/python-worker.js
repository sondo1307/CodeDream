// Chạy Python của học sinh bằng Pyodide trong Web Worker: không cần máy chủ chấm bài,
// và vòng lặp vô hạn chỉ treo worker (trang chính dừng worker khi quá giờ).
importScripts("https://cdn.jsdelivr.net/pyodide/v0.26.4/full/pyodide.js");

const HARNESS = `
import sys, io, traceback

def chay_bai(code, dau_vao):
    cu_in, cu_out = sys.stdin, sys.stdout
    sys.stdin = io.StringIO(dau_vao)
    out = io.StringIO()
    sys.stdout = out
    loai, loi = None, None
    try:
        exec(compile(code, "bai.py", "exec"), {"__name__": "__main__"})
    except SyntaxError as e:
        loai, loi = "CE", "".join(traceback.format_exception_only(type(e), e))
    except BaseException as e:
        loai = "RE"
        khung = [f for f in traceback.extract_tb(e.__traceback__) if f.filename == "bai.py"]
        loi = "Traceback:\\n" + "".join(traceback.format_list(khung)) + f"{type(e).__name__}: {e}"
    finally:
        sys.stdin, sys.stdout = cu_in, cu_out
    return [out.getvalue(), loai, loi]
`;

let pyodide;
const sanSang = (async () => {
  pyodide = await loadPyodide();
  pyodide.runPython(HARNESS);
  postMessage({ loai: "san-sang" });
})();

onmessage = async (e) => {
  await sanSang;
  const { id, code, dauVao } = e.data;
  try {
    const kq = pyodide.globals.get("chay_bai")(code, dauVao ?? "").toJs();
    postMessage({ loai: "ket-qua", id, dauRa: kq[0], loaiLoi: kq[1], thongBaoLoi: kq[2] });
  } catch (err) {
    postMessage({ loai: "ket-qua", id, dauRa: "", loaiLoi: "RE", thongBaoLoi: String(err) });
  }
};
