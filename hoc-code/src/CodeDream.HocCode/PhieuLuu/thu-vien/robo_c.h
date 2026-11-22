/* Thư viện Robo phiêu lưu cho C (C11). Máy chủ tự thêm file này khi biên dịch (gcc -include robo.h): em không cần
 * #include, cứ dùng đối tượng `robo` có sẵn (đã có sẵn cả stdio.h, stdlib.h, string.h, stdbool.h):
 *
 *     robo.di_phai(2);   robo.di_phai();          // không ghi số ô = đi 1 ô
 *     robo.nhat();       robo.nhay("phai");
 *     if (robo.co_tuong("phai")) ...               // co_tuong, co_bay, thay_da_quy, den_dich trả về bool
 *
 * Đọc bảng: C không có kiểu "gì cũng được" như Python, nên mỗi kiểu giá trị một lệnh (tất cả đều là lệnh doc_bang):
 *     int x = robo.doc_bang();                     // bảng ghi một số
 *     char *s = robo.doc_chu();                    // bảng ghi chữ (bản sao riêng, em sửa được)
 *     int a[100]; int n = robo.doc_day(a);         // bảng ghi dãy số [3, 1, 4]: n là số phần tử
 *     int m[20][20]; int h, c; robo.doc_ma_tran(m, &h, &c);   // bảng ghi bảng số [[1, 2], [3, 4]]: h hàng, c cột
 *     char *ds[100]; int k = robo.doc_day_chu(ds); // bảng ghi dãy chữ ["ab", "cd"]
 * Mở cửa (tất cả đều là lệnh mo_cua):
 *     robo.mo_cua(12);  robo.mo_cua(x * 2);        // mã là số
 *     robo.mo_cua("abc");  robo.mo_cua(s);         // mã là chữ (dùng ngoặc kép "A", vì 'A' trong C là số 65)
 *     robo.mo_cua_day(a, n);                       // mã là dãy số: n phần tử đầu của mảng a
 * Kiểu chơi vẽ tranh, kho hộp, quái tuần tra, nông trại:
 *     robo.to_mau("do");  char *m = robo.mau_o();  // mau_o trả bản sao riêng ("" nếu ô chưa tô)
 *     robo.nhac_hop();  robo.dat_hop();            // xem_hop, so_hop, dang_cam trả về int (0 nếu trống)
 *     robo.doi();  if (robo.co_quai("phai")) ...   // co_quai trả về bool
 *     robo.gieo();  robo.tuoi();  robo.thu_hoach(); int k = robo.xem_dat();   // xem_dat: -2, -1 hoặc k >= 0
 *
 * Cách chạy: mỗi lệnh xả stdout, gửi một dòng JSON {"goi","doi","dong"} cho luật chơi qua ống dẫn số $ROBO_RA, rồi chờ
 * trả lời một dòng JSON từ ống dẫn số $ROBO_VAO ({"tra": giá trị} hoặc {"dung": true}: Robo đã dừng, chương trình thoát
 * luôn mã 0). Mỗi lệnh là một macro để gửi kèm số dòng (__LINE__) của code học sinh. Mọi thứ bên trong có tiền tố _robo_.
 */
#ifndef ROBO_PHIEU_LUU_C_H
#define ROBO_PHIEU_LUU_C_H

#include <limits.h>
#include <math.h>
#include <signal.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>

#define _ROBO_HAM static __attribute__((unused))

/* ---------------------------------------------------------------- giá trị JSON */

enum { _ROBO_RONG, _ROBO_LOGIC, _ROBO_SO, _ROBO_THUC, _ROBO_CHU, _ROBO_DAY };

typedef struct _robo_gt {
    int kieu;
    long long so;
    double thuc;
    char *chu;
    struct _robo_gt *ds;
    int n;
} _robo_gt;

static int _robo_dong_cuoi = 0;   /* dòng của lệnh robo gần nhất (để báo khi chương trình bị lỗi) */

_ROBO_HAM void _robo_thoat_dung(void) {
    fflush(stdout);
    _Exit(0);
}

_ROBO_HAM void _robo_loi(int dong, const char *chu) {
    fflush(stdout);
    if (dong > 0) fprintf(stderr, "Dòng %d: %s\n", dong, chu);
    else fprintf(stderr, "%s\n", chu);
    fflush(stderr);
    _Exit(3);
}

_ROBO_HAM void *_robo_cap(size_t n) {
    void *p = malloc(n ? n : 1);
    if (!p) _robo_loi(0, "Hết bộ nhớ.");
    return p;
}

_ROBO_HAM void _robo_xoa(_robo_gt *g) {
    int i;
    if (!g) return;
    if (g->kieu == _ROBO_CHU) free(g->chu);
    if (g->kieu == _ROBO_DAY) {
        for (i = 0; i < g->n; i++) _robo_xoa(&g->ds[i]);
        free(g->ds);
    }
    g->kieu = _ROBO_RONG;
}

/* ---------------------------------------------------------------- chuỗi động */

typedef struct { char *p; size_t n, cap; } _robo_chuoi;

_ROBO_HAM void _robo_them(_robo_chuoi *b, const char *s, size_t n) {
    if (b->n + n + 1 > b->cap) {
        size_t moi = b->cap ? b->cap * 2 : 128;
        while (moi < b->n + n + 1) moi *= 2;
        char *p = (char *)realloc(b->p, moi);
        if (!p) _robo_loi(0, "Hết bộ nhớ.");
        b->p = p;
        b->cap = moi;
    }
    memcpy(b->p + b->n, s, n);
    b->n += n;
    b->p[b->n] = 0;
}

_ROBO_HAM void _robo_them_chu(_robo_chuoi *b, const char *s) { _robo_them(b, s, strlen(s)); }

_ROBO_HAM void _robo_them_so(_robo_chuoi *b, long long x) {
    char t[32];
    snprintf(t, sizeof t, "%lld", x);
    _robo_them_chu(b, t);
}

_ROBO_HAM void _robo_them_thuc(_robo_chuoi *b, double x) {
    char t[64];
    if (x != x || x > 1e308 || x < -1e308) { _robo_them_chu(b, "null"); return; }
    if (x == floor(x) && x > -1e15 && x < 1e15) { _robo_them_so(b, (long long)x); return; }
    snprintf(t, sizeof t, "%.17g", x);
    _robo_them_chu(b, t);
}

_ROBO_HAM void _robo_them_json_chu(_robo_chuoi *b, const char *s) {
    const unsigned char *c = (const unsigned char *)(s ? s : "");
    _robo_them(b, "\"", 1);
    for (; *c; c++) {
        char t[8];
        if (*c == '"' || *c == '\\') { t[0] = '\\'; t[1] = (char)*c; _robo_them(b, t, 2); }
        else if (*c == '\n') _robo_them(b, "\\n", 2);
        else if (*c == '\t') _robo_them(b, "\\t", 2);
        else if (*c == '\r') _robo_them(b, "\\r", 2);
        else if (*c < 0x20 || *c == 0x7f) { snprintf(t, sizeof t, "\\u%04x", *c); _robo_them_chu(b, t); }
        else if (*c >= 0x80) {
            /* giữ ký tự UTF-8 đúng; byte lẻ (không phải UTF-8) đổi thành dấu ? để luật chơi đọc được */
            int k = *c >= 0xF0 && *c < 0xF5 ? 3 : *c >= 0xE0 ? 2 : *c >= 0xC2 && *c < 0xE0 ? 1 : -1, j;
            for (j = 1; k > 0 && j <= k; j++)
                if ((c[j] & 0xC0) != 0x80) k = -1;
            if (k < 0) _robo_them(b, "?", 1);
            else { _robo_them(b, (const char *)c, (size_t)k + 1); c += k; }
        }
        else _robo_them(b, (const char *)c, 1);
    }
    _robo_them(b, "\"", 1);
}

/* ---------------------------------------------------------------- đọc JSON trả lời */

_ROBO_HAM void _robo_doc_gt(const char **s, _robo_gt *g);

_ROBO_HAM void _robo_cach(const char **s) {
    while (**s == ' ' || **s == '\t' || **s == '\r' || **s == '\n') (*s)++;
}

_ROBO_HAM void _robo_utf8(_robo_chuoi *b, unsigned m) {
    char t[4];
    if (m < 0x80) { t[0] = (char)m; _robo_them(b, t, 1); }
    else if (m < 0x800) { t[0] = (char)(0xC0 | (m >> 6)); t[1] = (char)(0x80 | (m & 0x3F)); _robo_them(b, t, 2); }
    else if (m < 0x10000) {
        t[0] = (char)(0xE0 | (m >> 12)); t[1] = (char)(0x80 | ((m >> 6) & 0x3F)); t[2] = (char)(0x80 | (m & 0x3F));
        _robo_them(b, t, 3);
    } else {
        t[0] = (char)(0xF0 | (m >> 18)); t[1] = (char)(0x80 | ((m >> 12) & 0x3F));
        t[2] = (char)(0x80 | ((m >> 6) & 0x3F)); t[3] = (char)(0x80 | (m & 0x3F));
        _robo_them(b, t, 4);
    }
}

_ROBO_HAM unsigned _robo_hex4(const char **s) {
    unsigned m = 0;
    int i;
    for (i = 0; i < 4 && **s; i++, (*s)++) {
        char c = **s;
        m = m * 16 + (unsigned)(c >= '0' && c <= '9' ? c - '0' : c >= 'a' && c <= 'f' ? c - 'a' + 10 : c >= 'A' && c <= 'F' ? c - 'A' + 10 : 0);
    }
    return m;
}

_ROBO_HAM char *_robo_doc_chuoi_json(const char **s) {
    _robo_chuoi b = {0, 0, 0};
    _robo_them(&b, "", 0);
    (*s)++;
    while (**s && **s != '"') {
        char c = *(*s)++;
        if (c != '\\' || !**s) { _robo_them(&b, &c, 1); continue; }
        c = *(*s)++;
        switch (c) {
            case 'n': _robo_them(&b, "\n", 1); break;
            case 't': _robo_them(&b, "\t", 1); break;
            case 'r': _robo_them(&b, "\r", 1); break;
            case 'b': _robo_them(&b, "\b", 1); break;
            case 'f': _robo_them(&b, "\f", 1); break;
            case 'u': {
                unsigned m = _robo_hex4(s);
                if (m >= 0xD800 && m < 0xDC00 && (*s)[0] == '\\' && (*s)[1] == 'u') {
                    *s += 2;
                    m = 0x10000 + ((m - 0xD800) << 10) + (_robo_hex4(s) - 0xDC00);
                }
                _robo_utf8(&b, m);
                break;
            }
            default: _robo_them(&b, &c, 1);
        }
    }
    if (**s == '"') (*s)++;
    return b.p;
}

_ROBO_HAM void _robo_doc_gt(const char **s, _robo_gt *g) {
    memset(g, 0, sizeof *g);
    _robo_cach(s);
    if (**s == '"') { g->kieu = _ROBO_CHU; g->chu = _robo_doc_chuoi_json(s); }
    else if (**s == '[') {
        int cap = 0;
        g->kieu = _ROBO_DAY;
        (*s)++;
        _robo_cach(s);
        if (**s == ']') { (*s)++; return; }
        while (**s) {
            if (g->n == cap) {
                _robo_gt *p;
                cap = cap ? cap * 2 : 8;
                p = (_robo_gt *)realloc(g->ds, sizeof(_robo_gt) * (size_t)cap);
                if (!p) _robo_loi(0, "Hết bộ nhớ.");
                g->ds = p;
            }
            _robo_doc_gt(s, &g->ds[g->n++]);
            _robo_cach(s);
            if (**s == ',') { (*s)++; continue; }
            if (**s == ']') (*s)++;
            break;
        }
    } else if (**s == '{') {   /* không dùng tới: bỏ qua */
        int sau = 0;
        for (; **s; (*s)++) {
            if (**s == '{') sau++;
            else if (**s == '}' && --sau == 0) { (*s)++; break; }
        }
    } else if (strncmp(*s, "true", 4) == 0) { g->kieu = _ROBO_LOGIC; g->so = 1; *s += 4; }
    else if (strncmp(*s, "false", 5) == 0) { g->kieu = _ROBO_LOGIC; *s += 5; }
    else if (strncmp(*s, "null", 4) == 0) { *s += 4; }
    else {
        const char *d = *s;
        int thuc = 0;
        while (**s && strchr("0123456789+-.eE", **s)) {
            if (strchr(".eE", **s)) thuc = 1;
            (*s)++;
        }
        if (*s == d) { (*s)++; return; }
        g->thuc = strtod(d, NULL);
        if (thuc) { g->kieu = _ROBO_THUC; g->so = (long long)g->thuc; }
        else { g->kieu = _ROBO_SO; g->so = strtoll(d, NULL, 10); }
    }
}

/* ---------------------------------------------------------------- ống dẫn và gửi lệnh */

static int _robo_fd_ra = -1, _robo_fd_vao = -1;
static _robo_chuoi _robo_dem_vao = {0, 0, 0};

_ROBO_HAM void _robo_khi_loi(int so) {
    /* chương trình bị dừng (truy cập sai bộ nhớ, chia cho 0...): báo dòng của lệnh robo cuối cùng rồi dừng như cũ */
    char t[160] = "(Lỗi xảy ra sau lệnh robo ở dòng ";
    size_t n = strlen(t);
    int d = _robo_dong_cuoi, k = 1000000;
    if (d > 0) {
        while (k > 1 && d < k) k /= 10;
        for (; k >= 1; k /= 10) t[n++] = (char)('0' + d / k % 10);
        t[n++] = '.'; t[n++] = ')'; t[n++] = '\n';
        if (write(2, t, n) < 0) { /* không làm gì */ }
    }
    signal(so, SIG_DFL);
    raise(so);
}

__attribute__((constructor)) _ROBO_HAM void _robo_khoi_dong(void) {
    setvbuf(stdout, NULL, _IOLBF, 0);   /* in ra từng dòng: chương trình có bị lỗi thì dòng đã in vẫn hiện */
    signal(SIGSEGV, _robo_khi_loi);
    signal(SIGFPE, _robo_khi_loi);
#ifdef SIGBUS
    signal(SIGBUS, _robo_khi_loi);
#endif
}

_ROBO_HAM void _robo_mo_ong(void) {
    const char *r, *v;
    if (_robo_fd_ra >= 0) return;
    r = getenv("ROBO_RA");
    v = getenv("ROBO_VAO");
    if (!r || !v || !*r || !*v) {
        fprintf(stderr, "Chương trình này phải chạy trong trang Robo phiêu lưu (bấm Chạy hoặc Nộp).\n");
        exit(2);
    }
    _robo_fd_ra = atoi(r);
    _robo_fd_vao = atoi(v);
}

/* Gửi lệnh ten với đối số doi (đã là JSON, "" nếu không có), trả về giá trị "tra". Nhận "dung" hoặc hết dòng: thoát. */
_ROBO_HAM _robo_gt _robo_goi(const char *ten, const char *doi, int dong) {
    _robo_chuoi b = {0, 0, 0};
    const char *s, *k;
    size_t da = 0;
    _robo_gt g;
    char *dau;
    _robo_mo_ong();
    _robo_dong_cuoi = dong;
    fflush(stdout);
    _robo_them_chu(&b, "{\"goi\":\"");
    _robo_them_chu(&b, ten);
    _robo_them_chu(&b, "\",\"doi\":[");
    _robo_them_chu(&b, doi);
    _robo_them_chu(&b, "],\"dong\":");
    _robo_them_so(&b, dong);
    _robo_them_chu(&b, "}\n");
    while (da < b.n) {
        ssize_t w = write(_robo_fd_ra, b.p + da, b.n - da);
        if (w <= 0) { free(b.p); _robo_thoat_dung(); }
        da += (size_t)w;
    }
    free(b.p);
    /* đọc một dòng trả lời */
    while (!(_robo_dem_vao.p && (dau = (char *)memchr(_robo_dem_vao.p, '\n', _robo_dem_vao.n)) != NULL)) {
        char t[4096];
        ssize_t r = read(_robo_fd_vao, t, sizeof t);
        if (r <= 0) _robo_thoat_dung();
        _robo_them(&_robo_dem_vao, t, (size_t)r);
    }
    *dau = 0;
    s = _robo_dem_vao.p;
    if (strstr(s, "\"tra\"") == NULL) _robo_thoat_dung();   /* {"dung": true} hoặc dòng lạ */
    k = strchr(strstr(s, "\"tra\"") + 5, ':');
    if (!k) _robo_thoat_dung();
    k++;
    _robo_doc_gt(&k, &g);
    /* bỏ dòng đã đọc khỏi bộ đệm */
    {
        size_t con = _robo_dem_vao.n - (size_t)(dau + 1 - _robo_dem_vao.p);
        memmove(_robo_dem_vao.p, dau + 1, con);
        _robo_dem_vao.n = con;
        _robo_dem_vao.p[con] = 0;
    }
    return g;
}

_ROBO_HAM void _robo_goi_bo(const char *ten, const char *doi, int dong) {
    _robo_gt g = _robo_goi(ten, doi, dong);
    _robo_xoa(&g);
}

_ROBO_HAM bool _robo_goi_logic(const char *ten, const char *doi, int dong) {
    _robo_gt g = _robo_goi(ten, doi, dong);
    bool kq = g.kieu == _ROBO_LOGIC || g.kieu == _ROBO_SO ? g.so != 0 : g.kieu == _ROBO_THUC ? g.thuc != 0
            : g.kieu == _ROBO_CHU ? g.chu[0] != 0 : g.kieu == _ROBO_DAY ? g.n > 0 : false;
    _robo_xoa(&g);
    return kq;
}


/* ---------------------------------------------------------------- các lệnh */

_ROBO_HAM void _robo_di(const char *ten, double so_o, int dong) {
    _robo_chuoi b = {0, 0, 0};
    _robo_them_thuc(&b, so_o);
    _robo_goi_bo(ten, b.p, dong);
    free(b.p);
}
_ROBO_HAM void _robo_di_len(double so_o, int dong) { _robo_di("di_len", so_o, dong); }
_ROBO_HAM void _robo_di_xuong(double so_o, int dong) { _robo_di("di_xuong", so_o, dong); }
_ROBO_HAM void _robo_di_trai(double so_o, int dong) { _robo_di("di_trai", so_o, dong); }
_ROBO_HAM void _robo_di_phai(double so_o, int dong) { _robo_di("di_phai", so_o, dong); }
_ROBO_HAM void _robo_nhat(int dong) { _robo_goi_bo("nhat", "", dong); }

_ROBO_HAM void _robo_nhay(const char *huong, int dong) {
    _robo_chuoi b = {0, 0, 0};
    _robo_them_json_chu(&b, huong);
    _robo_goi_bo("nhay", b.p, dong);
    free(b.p);
}
_ROBO_HAM bool _robo_hoi_huong(const char *ten, const char *huong, int dong) {
    _robo_chuoi b = {0, 0, 0};
    bool kq;
    _robo_them_json_chu(&b, huong);
    kq = _robo_goi_logic(ten, b.p, dong);
    free(b.p);
    return kq;
}
_ROBO_HAM bool _robo_co_tuong(const char *huong, int dong) { return _robo_hoi_huong("co_tuong", huong, dong); }
_ROBO_HAM bool _robo_co_bay(const char *huong, int dong) { return _robo_hoi_huong("co_bay", huong, dong); }
_ROBO_HAM bool _robo_thay_da_quy(int dong) { return _robo_goi_logic("thay_da_quy", "", dong); }
_ROBO_HAM bool _robo_den_dich(int dong) { return _robo_goi_logic("den_dich", "", dong); }

/* Kiểu chơi mới: vẽ tranh, kho hộp, quái tuần tra, nông trại. */
_ROBO_HAM int _robo_goi_so(const char *ten, const char *doi, int dong) {
    _robo_gt g = _robo_goi(ten, doi, dong);
    int x = g.kieu == _ROBO_SO || g.kieu == _ROBO_LOGIC || g.kieu == _ROBO_THUC ? (int)g.so : 0;
    _robo_xoa(&g);
    return x;
}
_ROBO_HAM void _robo_to_mau(const char *mau, int dong) {
    _robo_chuoi b = {0, 0, 0};
    _robo_them_json_chu(&b, mau);
    _robo_goi_bo("to_mau", b.p, dong);
    free(b.p);
}
_ROBO_HAM char *_robo_mau_o(int dong) {
    _robo_gt g = _robo_goi("mau_o", "", dong);
    char *s;
    if (g.kieu == _ROBO_CHU) { s = g.chu; g.kieu = _ROBO_RONG; }   /* giữ chuỗi cho em dùng, không xoá */
    else { s = (char *)_robo_cap(1); s[0] = 0; _robo_xoa(&g); }
    return s;
}
_ROBO_HAM void _robo_nhac_hop(int dong) { _robo_goi_bo("nhac_hop", "", dong); }
_ROBO_HAM void _robo_dat_hop(int dong) { _robo_goi_bo("dat_hop", "", dong); }
_ROBO_HAM int _robo_xem_hop(int dong) { return _robo_goi_so("xem_hop", "", dong); }
_ROBO_HAM int _robo_so_hop(int dong) { return _robo_goi_so("so_hop", "", dong); }
_ROBO_HAM int _robo_dang_cam(int dong) { return _robo_goi_so("dang_cam", "", dong); }
_ROBO_HAM void _robo_doi(int dong) { _robo_goi_bo("doi", "", dong); }
_ROBO_HAM bool _robo_co_quai(const char *huong, int dong) { return _robo_hoi_huong("co_quai", huong, dong); }
_ROBO_HAM void _robo_gieo(int dong) { _robo_goi_bo("gieo", "", dong); }
_ROBO_HAM void _robo_tuoi(int dong) { _robo_goi_bo("tuoi", "", dong); }
_ROBO_HAM void _robo_thu_hoach(int dong) { _robo_goi_bo("thu_hoach", "", dong); }
_ROBO_HAM int _robo_xem_dat(int dong) { return _robo_goi_so("xem_dat", "", dong); }

/* Bảng ghi kiểu khác kiểu em đọc: thông báo dễ hiểu, chỉ đúng lệnh cần dùng. */
_ROBO_HAM void _robo_sai_kieu(const _robo_gt *g, const char *muon, int dong) {
    char t[400];
    const char *co, *dung;
    switch (g->kieu) {
        case _ROBO_SO: case _ROBO_LOGIC: co = "một số"; dung = "int x = robo.doc_bang();"; break;
        case _ROBO_THUC: co = "một số thập phân"; dung = "int x = robo.doc_bang(); (phần lẻ bị bỏ)"; break;
        case _ROBO_CHU: co = "chữ (chuỗi)"; dung = "char *s = robo.doc_chu();"; break;
        case _ROBO_DAY:
            if (g->n > 0 && g->ds[0].kieu == _ROBO_DAY) { co = "bảng số nhiều hàng"; dung = "robo.doc_ma_tran(m, &h, &c);"; }
            else if (g->n > 0 && g->ds[0].kieu == _ROBO_CHU) { co = "một dãy chữ"; dung = "int n = robo.doc_day_chu(ds);"; }
            else { co = "một dãy số"; dung = "int n = robo.doc_day(a);"; }
            break;
        default: co = "giá trị rỗng"; dung = "lệnh đọc khác";
    }
    snprintf(t, sizeof t, "Bảng ghi %s, không phải %s. Em đọc bằng: %s", co, muon, dung);
    _robo_loi(dong, t);
}

_ROBO_HAM _robo_gt _robo_doc(int dong) { return _robo_goi("doc_bang", "", dong); }

_ROBO_HAM int _robo_so_int(const _robo_gt *g, const char *muon, int dong) {
    if (g->kieu != _ROBO_SO && g->kieu != _ROBO_LOGIC && g->kieu != _ROBO_THUC) _robo_sai_kieu(g, muon, dong);
    if (g->so > INT_MAX || g->so < INT_MIN) _robo_loi(dong, "Số trên bảng quá lớn, không vừa kiểu int: em dùng long long nhé.");
    return (int)g->so;
}

_ROBO_HAM int _robo_doc_bang(int dong) {
    _robo_gt g = _robo_doc(dong);
    int x = _robo_so_int(&g, "một số", dong);
    _robo_xoa(&g);
    return x;
}

_ROBO_HAM char *_robo_doc_chu(int dong) {
    _robo_gt g = _robo_doc(dong);
    char *s;
    if (g.kieu != _ROBO_CHU) _robo_sai_kieu(&g, "chữ", dong);
    s = g.chu;   /* giữ chuỗi cho em dùng, không xoá */
    g.kieu = _ROBO_RONG;
    return s;
}

_ROBO_HAM void _robo_qua_dai(int dong, const char *ten, long long co, long long can) {
    char t[300];
    snprintf(t, sizeof t, "Mảng em khai báo%s chỉ chứa được %lld phần tử nhưng bảng có %lld. Em khai báo mảng lớn hơn nhé.", ten, co, can);
    _robo_loi(dong, t);
}

_ROBO_HAM int _robo_doc_day(int *a, long long toi_da, int dong) {
    _robo_gt g = _robo_doc(dong);
    int i, n;
    if (g.kieu != _ROBO_DAY || (g.n > 0 && g.ds[0].kieu == _ROBO_DAY) || (g.n > 0 && g.ds[0].kieu == _ROBO_CHU))
        _robo_sai_kieu(&g, "một dãy số", dong);
    if (g.n > toi_da) _robo_qua_dai(dong, "", toi_da, g.n);
    for (i = 0; i < g.n; i++) a[i] = _robo_so_int(&g.ds[i], "một dãy số", dong);
    n = g.n;
    _robo_xoa(&g);
    return n;
}

_ROBO_HAM void _robo_doc_ma_tran(int *m, long long toi_da_hang, long long toi_da_cot, int *so_hang, int *so_cot, int dong) {
    _robo_gt g = _robo_doc(dong);
    int i, j, cot = 0;
    if (g.kieu != _ROBO_DAY || (g.n > 0 && g.ds[0].kieu != _ROBO_DAY)) _robo_sai_kieu(&g, "bảng số nhiều hàng", dong);
    for (i = 0; i < g.n; i++) {
        if (g.ds[i].kieu != _ROBO_DAY) _robo_sai_kieu(&g, "bảng số nhiều hàng", dong);
        if (g.ds[i].n > cot) cot = g.ds[i].n;
    }
    if (g.n > toi_da_hang) _robo_qua_dai(dong, " (số hàng)", toi_da_hang, g.n);
    if (cot > toi_da_cot) _robo_qua_dai(dong, " (số cột)", toi_da_cot, cot);
    for (i = 0; i < g.n; i++)
        for (j = 0; j < cot; j++)
            m[(long long)i * toi_da_cot + j] = j < g.ds[i].n ? _robo_so_int(&g.ds[i].ds[j], "bảng số nhiều hàng", dong) : 0;
    if (so_hang) *so_hang = g.n;
    if (so_cot) *so_cot = cot;
    _robo_xoa(&g);
}

_ROBO_HAM int _robo_doc_day_chu(char **a, long long toi_da, int dong) {
    _robo_gt g = _robo_doc(dong);
    int i, n;
    if (g.kieu != _ROBO_DAY || (g.n > 0 && g.ds[0].kieu != _ROBO_CHU)) _robo_sai_kieu(&g, "một dãy chữ", dong);
    if (g.n > toi_da) _robo_qua_dai(dong, "", toi_da, g.n);
    for (i = 0; i < g.n; i++) {
        if (g.ds[i].kieu != _ROBO_CHU) _robo_sai_kieu(&g.ds[i], "chữ", dong);
        a[i] = g.ds[i].chu;
        g.ds[i].kieu = _ROBO_RONG;
    }
    n = g.n;
    _robo_xoa(&g);
    return n;
}

/* mã cửa: giá trị gói sẵn thành JSON */
typedef struct { char *json; } _robo_ma;

_ROBO_HAM _robo_ma _robo_ma_so(long long x) { _robo_chuoi b = {0, 0, 0}; _robo_them_so(&b, x); _robo_ma m = {b.p}; return m; }
_ROBO_HAM _robo_ma _robo_ma_uso(unsigned long long x) {
    _robo_chuoi b = {0, 0, 0};
    char t[32];
    snprintf(t, sizeof t, "%llu", x);
    _robo_them_chu(&b, t);
    _robo_ma m = {b.p};
    return m;
}
_ROBO_HAM _robo_ma _robo_ma_thuc(double x) { _robo_chuoi b = {0, 0, 0}; _robo_them_thuc(&b, x); _robo_ma m = {b.p}; return m; }
_ROBO_HAM _robo_ma _robo_ma_chu(const char *s) { _robo_chuoi b = {0, 0, 0}; _robo_them_json_chu(&b, s); _robo_ma m = {b.p}; return m; }
_ROBO_HAM _robo_ma _robo_ma_ky_tu(char c) { char s[2] = {c, 0}; return _robo_ma_chu(s); }
_ROBO_HAM _robo_ma _robo_ma_logic(bool x) { return _robo_ma_so(x ? 1 : 0); }

_ROBO_HAM void _robo_mo_cua(_robo_ma ma, int dong) {
    _robo_goi_bo("mo_cua", ma.json, dong);
    free(ma.json);
}

_ROBO_HAM void _robo_mo_cua_day(const int *a, int n, int dong) {
    _robo_chuoi b = {0, 0, 0};
    int i;
    if (n < 0) n = 0;
    _robo_them(&b, "[", 1);
    for (i = 0; i < n; i++) {
        if (i) _robo_them(&b, ",", 1);
        _robo_them_so(&b, a[i]);
    }
    _robo_them(&b, "]", 1);
    _robo_goi_bo("mo_cua", b.p, dong);
    free(b.p);
}

/* ---------------------------------------------------------------- đối tượng robo */

struct _robo_t {
    void (*di_len)(double, int);
    void (*di_xuong)(double, int);
    void (*di_trai)(double, int);
    void (*di_phai)(double, int);
    void (*nhat)(int);
    void (*nhay)(const char *, int);
    bool (*co_tuong)(const char *, int);
    bool (*co_bay)(const char *, int);
    bool (*thay_da_quy)(int);
    bool (*den_dich)(int);
    int (*doc_bang)(int);
    char *(*doc_chu)(int);
    int (*doc_day)(int *, long long, int);
    void (*doc_ma_tran)(int *, long long, long long, int *, int *, int);
    int (*doc_day_chu)(char **, long long, int);
    void (*mo_cua)(_robo_ma, int);
    void (*mo_cua_day)(const int *, int, int);
    void (*to_mau)(const char *, int);
    char *(*mau_o)(int);
    void (*nhac_hop)(int);
    void (*dat_hop)(int);
    int (*xem_hop)(int);
    int (*so_hop)(int);
    int (*dang_cam)(int);
    void (*doi)(int);
    bool (*co_quai)(const char *, int);
    void (*gieo)(int);
    void (*tuoi)(int);
    void (*thu_hoach)(int);
    int (*xem_dat)(int);
};

__attribute__((unused)) static const struct _robo_t robo = {
    _robo_di_len, _robo_di_xuong, _robo_di_trai, _robo_di_phai, _robo_nhat, _robo_nhay, _robo_co_tuong, _robo_co_bay,
    _robo_thay_da_quy, _robo_den_dich, _robo_doc_bang, _robo_doc_chu, _robo_doc_day, _robo_doc_ma_tran,
    _robo_doc_day_chu, _robo_mo_cua, _robo_mo_cua_day, _robo_to_mau, _robo_mau_o, _robo_nhac_hop, _robo_dat_hop,
    _robo_xem_hop, _robo_so_hop, _robo_dang_cam, _robo_doi, _robo_co_quai, _robo_gieo, _robo_tuoi, _robo_thu_hoach,
    _robo_xem_dat,
};

/* Không ghi số ô thì đi 1 ô: "" #__VA_ARGS__ rỗng khi gọi robo.di_phai(). */
#define _robo_so_o(...) (sizeof(#__VA_ARGS__) == 1 ? 1.0 : (double)(__VA_ARGS__ + 0))
/* Mảng thật thì biết sức chứa; con trỏ (mảng truyền vào hàm) thì không biết, coi như đủ chỗ. */
#define _robo_la_con_tro(a) __builtin_types_compatible_p(__typeof__(a), __typeof__(&(a)[0]))
#define _robo_suc_chua(a) __builtin_choose_expr(_robo_la_con_tro(a), (long long)INT_MAX, (long long)(sizeof(a) / sizeof((a)[0])))
#define _robo_gia_tri_ma(x) _Generic((x), \
    char *: _robo_ma_chu, const char *: _robo_ma_chu, char: _robo_ma_ky_tu, bool: _robo_ma_logic, \
    float: _robo_ma_thuc, double: _robo_ma_thuc, long double: _robo_ma_thuc, \
    unsigned long: _robo_ma_uso, unsigned long long: _robo_ma_uso, default: _robo_ma_so)(x)

#define di_len(...) di_len(_robo_so_o(__VA_ARGS__), __LINE__)
#define di_xuong(...) di_xuong(_robo_so_o(__VA_ARGS__), __LINE__)
#define di_trai(...) di_trai(_robo_so_o(__VA_ARGS__), __LINE__)
#define di_phai(...) di_phai(_robo_so_o(__VA_ARGS__), __LINE__)
#define nhat() nhat(__LINE__)
#define nhay(huong) nhay((huong), __LINE__)
#define co_tuong(huong) co_tuong((huong), __LINE__)
#define co_bay(huong) co_bay((huong), __LINE__)
#define thay_da_quy() thay_da_quy(__LINE__)
#define den_dich() den_dich(__LINE__)
#define doc_bang() doc_bang(__LINE__)
#define doc_chu() doc_chu(__LINE__)
#define doc_day(a) doc_day((a), _robo_suc_chua(a), __LINE__)
#define doc_ma_tran(m, so_hang, so_cot) \
    doc_ma_tran(&(m)[0][0], _robo_suc_chua(m), (long long)(sizeof((m)[0]) / sizeof((m)[0][0])), (so_hang), (so_cot), __LINE__)
#define doc_day_chu(a) doc_day_chu((a), _robo_suc_chua(a), __LINE__)
#define mo_cua(ma) mo_cua(_robo_gia_tri_ma(ma), __LINE__)
#define mo_cua_day(a, n) mo_cua_day((a), (n), __LINE__)
#define to_mau(mau) to_mau((mau), __LINE__)
#define mau_o() mau_o(__LINE__)
#define nhac_hop() nhac_hop(__LINE__)
#define dat_hop() dat_hop(__LINE__)
#define xem_hop() xem_hop(__LINE__)
#define so_hop() so_hop(__LINE__)
#define dang_cam() dang_cam(__LINE__)
#define doi() doi(__LINE__)
#define co_quai(huong) co_quai((huong), __LINE__)
#define gieo() gieo(__LINE__)
#define tuoi() tuoi(__LINE__)
#define thu_hoach() thu_hoach(__LINE__)
#define xem_dat() xem_dat(__LINE__)

#endif
