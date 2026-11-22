// Thư viện Robo phiêu lưu cho Java. Máy chủ tự thêm file này khi biên dịch (javac Main.java Robo.java): em không cần
// import gì, chỉ cần có dòng tạo robo trong lớp Main (code mẫu có sẵn):
//     public class Main {
//         static Robo robo = new Robo();
//         public static void main(String[] args) {
//             robo.di_phai(2);                   int x = robo.doc_bang();
//             if (robo.co_tuong("phai")) { ... } robo.mo_cua(x * 2);
//             robo.to_mau("do");   robo.nhac_hop();   robo.doi();   robo.gieo();   (vẽ tranh, kho hộp, quái, nông trại)
//         }
//     }
// doc_bang() trả về giá trị của bảng: gán vào biến đúng kiểu, Java tự hiểu kiểu theo biến:
//     int n = robo.doc_bang();        String s = robo.doc_bang();        int[] a = robo.doc_bang();
//     int[][] m = robo.doc_bang();    String[] ds = robo.doc_bang();
// mo_cua(mã) nhận số, chuỗi, mảng (int[], String[], int[][]...) hoặc List.
// Lệnh nhìn trả về: mau_o() → String ("" nếu chưa tô); xem_hop(), so_hop(), dang_cam(), xem_dat() → int;
// co_quai(hướng) → boolean (như co_tuong). Các lệnh còn lại (to_mau, nhac_hop, dat_hop, doi, gieo, tuoi, thu_hoach) là void.
//
// Cách chạy: mỗi lệnh gửi một dòng JSON {"goi","doi","dong"} cho luật chơi qua ống dẫn ROBO_RA, rồi chờ trả lời một dòng
// JSON từ ống dẫn ROBO_VAO ({"tra": giá trị} hoặc {"dung": true}: Robo đã dừng, chương trình thoát luôn).
// "dong" là số dòng trong Main.java, tìm trong stack trace. Viết cho Java 11+ (máy chủ dùng Java 17).

import java.io.BufferedInputStream;
import java.io.ByteArrayOutputStream;
import java.io.FileDescriptor;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.io.PrintStream;
import java.lang.reflect.Array;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

public class Robo {

    // ------------------------------------------------------------------ lệnh cho học sinh

    public void di_len() { goi("di_len", "1"); }
    public void di_len(int so_o) { goi("di_len", String.valueOf(so_o)); }
    public void di_xuong() { goi("di_xuong", "1"); }
    public void di_xuong(int so_o) { goi("di_xuong", String.valueOf(so_o)); }
    public void di_trai() { goi("di_trai", "1"); }
    public void di_trai(int so_o) { goi("di_trai", String.valueOf(so_o)); }
    public void di_phai() { goi("di_phai", "1"); }
    public void di_phai(int so_o) { goi("di_phai", String.valueOf(so_o)); }
    public void nhat() { goi("nhat", ""); }
    public void nhay(String huong) { goi("nhay", json(huong)); }
    public boolean co_tuong(String huong) { return logic(goi("co_tuong", json(huong))); }
    public boolean co_bay(String huong) { return logic(goi("co_bay", json(huong))); }
    public boolean thay_da_quy() { return logic(goi("thay_da_quy", "")); }
    public boolean den_dich() { return logic(goi("den_dich", "")); }

    /** Giá trị trên bảng: Integer (số), String (chuỗi), int[] (mảng số), int[][] (mảng 2 chiều), String[] (mảng chuỗi). */
    @SuppressWarnings("unchecked")
    public <T> T doc_bang() {
        Object v = goi("doc_bang", "");
        daDocBang = true;
        return (T) v;
    }

    /** Mở cửa bằng mã: số, chuỗi, mảng hoặc List. */
    public void mo_cua(Object ma) { goi("mo_cua", json(ma)); }

    // ---- vẽ tranh (Cọ vẽ), kho hộp (Tay nâng), quái tuần tra (Đồng hồ cát, Kính dò đường), nông trại (Bộ làm vườn)

    /** Tô ô Robo đang đứng: "do", "cam", "vang", "xanh", "lam", "tim", "hong", "nau", "den", "trang". */
    public void to_mau(String mau) { goi("to_mau", json(mau)); }
    /** Màu của ô đang đứng ("" nếu chưa tô). */
    public String mau_o() { return chu(goi("mau_o", "")); }
    public void nhac_hop() { goi("nhac_hop", ""); }
    public void dat_hop() { goi("dat_hop", ""); }
    /** Số trên hộp trên cùng của chồng ô đang đứng (0 nếu không có hộp). */
    public int xem_hop() { return so(goi("xem_hop", "")); }
    /** Số hộp trong chồng ô đang đứng. */
    public int so_hop() { return so(goi("so_hop", "")); }
    /** Số trên hộp Robo đang cầm (0 nếu tay không). */
    public int dang_cam() { return so(goi("dang_cam", "")); }
    public void doi() { goi("doi", ""); }
    public boolean co_quai(String huong) { return logic(goi("co_quai", json(huong))); }
    public void gieo() { goi("gieo", ""); }
    public void tuoi() { goi("tuoi", ""); }
    public void thu_hoach() { goi("thu_hoach", ""); }
    /** -2: không phải đất, -1: đất trống, k >= 0: còn phải tưới k lần (0 là cây đã chín). */
    public int xem_dat() { return so(goi("xem_dat", "")); }

    // ------------------------------------------------------------------ bên trong

    private static OutputStream ra;
    private static InputStream vao;
    private static boolean daDocBang = false;
    private static final PrintStream LOI = new PrintStream(new FileOutputStream(FileDescriptor.err), true, StandardCharsets.UTF_8);

    static {
        Thread.setDefaultUncaughtExceptionHandler(Robo::xuLyNgoaiLe);
    }

    private static boolean logic(Object o) {
        if (o instanceof Boolean) return (Boolean) o;
        return o != null && !Integer.valueOf(0).equals(o);
    }

    private static int so(Object o) {
        if (o instanceof Number) return ((Number) o).intValue();
        if (o instanceof Boolean) return (Boolean) o ? 1 : 0;
        return 0;
    }

    private static String chu(Object o) { return o == null ? "" : o.toString(); }

    private static void moOng() {
        if (ra != null) return;
        String r = System.getenv("ROBO_RA");
        String v = System.getenv("ROBO_VAO");
        try {
            if (r == null || v == null) throw new IOException();
            ra = new FileOutputStream("/dev/fd/" + Integer.parseInt(r.trim()));
            vao = new BufferedInputStream(new FileInputStream("/dev/fd/" + Integer.parseInt(v.trim())));
        } catch (IOException | NumberFormatException e) {
            System.out.flush();
            LOI.println("Chương trình này phải chạy trong trang Robo phiêu lưu (bấm Chạy hoặc Nộp).");
            LOI.flush();
            Runtime.getRuntime().halt(2);
        }
    }

    /** Số dòng của Main.java đang gọi lệnh robo (khung Main.java đầu tiên trong stack trace). */
    private static String dongGoi() {
        for (StackTraceElement e : new Throwable().getStackTrace()) {
            if ("Main.java".equals(e.getFileName()) && e.getLineNumber() > 0) return String.valueOf(e.getLineNumber());
        }
        return "null";
    }

    private static synchronized Object goi(String ten, String doi) {
        moOng();
        System.out.flush();
        System.err.flush();
        String dong = "{\"goi\":\"" + ten + "\",\"doi\":[" + doi + "],\"dong\":" + dongGoi() + "}\n";
        String tl;
        try {
            ra.write(dong.getBytes(StandardCharsets.UTF_8));
            ra.flush();
            ByteArrayOutputStream b = new ByteArrayOutputStream();
            int c;
            while ((c = vao.read()) != -1 && c != '\n') b.write(c);
            tl = new String(b.toByteArray(), StandardCharsets.UTF_8);
        } catch (IOException e) {
            dung();
            return null;
        }
        if (tl.trim().isEmpty()) dung();
        Object o;
        try {
            o = new Doc(tl).giaTri();
        } catch (RuntimeException e) {
            dung();
            return null;
        }
        if (!(o instanceof Map) || !((Map<?, ?>) o).containsKey("tra")) dung();
        return doiKieu(((Map<?, ?>) o).get("tra"));
    }

    /** Robo đã dừng (thắng, thua hay lỗi): xả màn hình rồi thoát ngay, mã 0. */
    private static void dung() {
        System.out.flush();
        System.err.flush();
        Runtime.getRuntime().halt(0);
    }

    // ---- đổi giá trị JSON sang kiểu Java dễ dùng: List → int[], int[][], String[]...

    private static Object doiKieu(Object v) {
        if (!(v instanceof List)) return v;
        List<?> ds = (List<?>) v;
        List<Object> con = new ArrayList<>();
        for (Object x : ds) con.add(doiKieu(x));
        if (con.isEmpty()) return new int[0];
        Class<?> chung = null;
        boolean deuSoNguyen = true, deuSo = true;
        for (Object x : con) {
            Class<?> k = x == null ? Object.class : x.getClass();
            if (chung == null) chung = k;
            else if (chung != k) chung = Object.class;
            deuSoNguyen &= x instanceof Integer || x instanceof Long;
            deuSo &= x instanceof Number;
        }
        if (chung == Integer.class) {
            int[] a = new int[con.size()];
            for (int i = 0; i < a.length; i++) a[i] = (Integer) con.get(i);
            return a;
        }
        if (deuSoNguyen) {
            long[] a = new long[con.size()];
            for (int i = 0; i < a.length; i++) a[i] = ((Number) con.get(i)).longValue();
            return a;
        }
        if (deuSo) {
            double[] a = new double[con.size()];
            for (int i = 0; i < a.length; i++) a[i] = ((Number) con.get(i)).doubleValue();
            return a;
        }
        if (chung != Object.class && chung != null && chung != Boolean.class) {
            // String[], int[][], String[][]...
            Object a = Array.newInstance(chung, con.size());
            for (int i = 0; i < con.size(); i++) Array.set(a, i, con.get(i));
            return a;
        }
        if (chung == Boolean.class) {
            boolean[] a = new boolean[con.size()];
            for (int i = 0; i < a.length; i++) a[i] = (Boolean) con.get(i);
            return a;
        }
        return con.toArray();
    }

    // ---- viết JSON

    private static String json(Object v) {
        if (v == null) return "null";
        if (v instanceof Boolean) return v.toString();
        if (v instanceof Integer || v instanceof Long || v instanceof Short || v instanceof Byte
                || v instanceof java.math.BigInteger) return v.toString();
        if (v instanceof Double || v instanceof Float || v instanceof java.math.BigDecimal) {
            double x = ((Number) v).doubleValue();
            if (Double.isNaN(x) || Double.isInfinite(x)) return "null";
            if (x == Math.rint(x) && Math.abs(x) < 1e15) return String.valueOf((long) x);
            return String.valueOf(x);
        }
        if (v instanceof Character) return chuoi(String.valueOf(v));
        if (v instanceof CharSequence) return chuoi(v.toString());
        if (v instanceof char[]) return chuoi(new String((char[]) v));
        if (v.getClass().isArray()) {
            StringBuilder s = new StringBuilder("[");
            int n = Array.getLength(v);
            for (int i = 0; i < n; i++) {
                if (i > 0) s.append(',');
                s.append(json(Array.get(v, i)));
            }
            return s.append(']').toString();
        }
        if (v instanceof Iterable) {
            StringBuilder s = new StringBuilder("[");
            boolean dau = true;
            for (Object x : (Iterable<?>) v) {
                if (!dau) s.append(',');
                dau = false;
                s.append(json(x));
            }
            return s.append(']').toString();
        }
        System.out.flush();
        LOI.println("Robo không hiểu mã kiểu " + v.getClass().getSimpleName()
                + ". Mã cửa chỉ là số, chuỗi hoặc mảng (int[], String[], List...).");
        inDongMain(new Throwable().getStackTrace());
        Runtime.getRuntime().halt(3);
        return "null";
    }

    private static String chuoi(String s) {
        StringBuilder b = new StringBuilder("\"");
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c == '"' || c == '\\') b.append('\\').append(c);
            else if (c == '\n') b.append("\\n");
            else if (c == '\t') b.append("\\t");
            else if (c == '\r') b.append("\\r");
            else if (c < 0x20) b.append(String.format("\\u%04x", (int) c));
            else b.append(c);
        }
        return b.append('"').toString();
    }

    // ---- đọc JSON (đủ cho trả lời của luật chơi)

    private static final class Doc {
        private final String s;
        private int i = 0;

        Doc(String s) { this.s = s; }

        private void cach() { while (i < s.length() && Character.isWhitespace(s.charAt(i))) i++; }

        Object giaTri() {
            cach();
            if (i >= s.length()) throw new IllegalStateException();
            char c = s.charAt(i);
            if (c == '"') return chu();
            if (c == '[') {
                i++;
                List<Object> ds = new ArrayList<>();
                cach();
                if (i < s.length() && s.charAt(i) == ']') { i++; return ds; }
                while (true) {
                    ds.add(giaTri());
                    cach();
                    char d = s.charAt(i++);
                    if (d == ']') return ds;
                    if (d != ',') throw new IllegalStateException();
                }
            }
            if (c == '{') {
                i++;
                Map<String, Object> m = new java.util.LinkedHashMap<>();
                cach();
                if (i < s.length() && s.charAt(i) == '}') { i++; return m; }
                while (true) {
                    cach();
                    String k = chu();
                    cach();
                    if (s.charAt(i++) != ':') throw new IllegalStateException();
                    m.put(k, giaTri());
                    cach();
                    char d = s.charAt(i++);
                    if (d == '}') return m;
                    if (d != ',') throw new IllegalStateException();
                }
            }
            if (s.startsWith("true", i)) { i += 4; return Boolean.TRUE; }
            if (s.startsWith("false", i)) { i += 5; return Boolean.FALSE; }
            if (s.startsWith("null", i)) { i += 4; return null; }
            int j = i;
            while (j < s.length() && "+-.eE0123456789".indexOf(s.charAt(j)) >= 0) j++;
            String t = s.substring(i, j);
            i = j;
            if (t.isEmpty()) throw new IllegalStateException();
            if (t.contains(".") || t.contains("e") || t.contains("E")) return Double.parseDouble(t);
            long x = Long.parseLong(t);
            if (x >= Integer.MIN_VALUE && x <= Integer.MAX_VALUE) return (int) x;
            return x;
        }

        private String chu() {
            if (s.charAt(i) != '"') throw new IllegalStateException();
            i++;
            StringBuilder b = new StringBuilder();
            while (s.charAt(i) != '"') {
                char c = s.charAt(i++);
                if (c != '\\') { b.append(c); continue; }
                char e = s.charAt(i++);
                switch (e) {
                    case 'n': b.append('\n'); break;
                    case 't': b.append('\t'); break;
                    case 'r': b.append('\r'); break;
                    case 'b': b.append('\b'); break;
                    case 'f': b.append('\f'); break;
                    case 'u': b.append((char) Integer.parseInt(s.substring(i, i + 4), 16)); i += 4; break;
                    default: b.append(e);
                }
            }
            i++;
            return b.toString();
        }
    }

    // ---- ngoại lệ không ai bắt: lỗi kiểu khi gán doc_bang() thì giải thích tiếng Việt, còn lại in như Java bình thường

    private static void inDongMain(StackTraceElement[] st) {
        for (StackTraceElement e : st) {
            if ("Main.java".equals(e.getFileName())) LOI.println("\tat " + e);
        }
        LOI.flush();
    }

    private static String tenKieu(String lop) {
        switch (lop) {
            case "java.lang.Integer": return "số nguyên (int)";
            case "java.lang.Long": return "số nguyên lớn (long)";
            case "java.lang.Double": return "số thực (double)";
            case "java.lang.String": return "chuỗi (String)";
            case "java.lang.Character": return "ký tự (char)";
            case "java.lang.Boolean": return "đúng/sai (boolean)";
            case "[I": return "mảng số (int[])";
            case "[J": return "mảng số (long[])";
            case "[D": return "mảng số thực (double[])";
            case "[[I": return "mảng 2 chiều (int[][])";
            case "[Ljava.lang.String;": return "mảng chuỗi (String[])";
            case "[Ljava.lang.Object;": return "mảng (Object[])";
            case "java.util.List": return "danh sách (List)";
            case "java.util.ArrayList": return "danh sách (ArrayList)";
            default: return lop.startsWith("[") ? "mảng" : lop.replace("java.lang.", "").replace("java.util.", "");
        }
    }

    private static void xuLyNgoaiLe(Thread t, Throwable e) {
        System.out.flush();
        System.err.flush();
        String tb = e.getMessage();
        java.util.regex.Matcher m = tb == null ? null
                : java.util.regex.Pattern.compile("class (\\S+) cannot be cast to class (\\S+)").matcher(tb);
        if (daDocBang && e instanceof ClassCastException && m != null && m.find()) {
            String co = tenKieu(m.group(1)), can = tenKieu(m.group(2));
            String goiY = m.group(1).equals("java.lang.Integer") ? " Ví dụ: int n = robo.doc_bang();"
                    : m.group(1).equals("java.lang.String") ? " Ví dụ: String s = robo.doc_bang();"
                    : m.group(1).equals("[I") ? " Ví dụ: int[] a = robo.doc_bang();"
                    : m.group(1).equals("[[I") ? " Ví dụ: int[][] m = robo.doc_bang();"
                    : m.group(1).equals("[Ljava.lang.String;") ? " Ví dụ: String[] ds = robo.doc_bang();" : "";
            LOI.println("Giá trị đọc từ bảng là " + co + ", không gán vào biến kiểu " + can
                    + " được: em xem lại kiểu của biến nhé." + goiY);
            inDongMain(e.getStackTrace());
            Runtime.getRuntime().halt(1);
        }
        // như Java bình thường: Exception in thread "main" ...
        LOI.print("Exception in thread \"" + t.getName() + "\" ");
        e.printStackTrace(LOI);
        LOI.flush();
        Runtime.getRuntime().halt(1);
    }
}
