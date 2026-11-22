// Thư viện Robo phiêu lưu cho C++. Máy chủ tự thêm file này khi biên dịch (g++ -include robo.h): em không cần
// #include, cứ dùng đối tượng `robo` có sẵn:
//     robo.di_phai(2);                 int x = robo.doc_bang();
//     if (robo.co_tuong("phai")) ...   robo.mo_cua(x * 2);
//     robo.to_mau("do");   robo.nhac_hop();   robo.doi();   robo.gieo();   (kiểu chơi vẽ tranh, kho hộp, quái, nông trại)
// doc_bang() trả về giá trị của bảng: gán vào biến đúng kiểu (int, string, vector<int>, vector<vector<int>>...).
//
// Cách chạy: mỗi lệnh gửi một dòng JSON {"goi","doi","dong"} cho luật chơi qua ống dẫn ROBO_RA, rồi chờ trả lời một dòng
// JSON từ ống dẫn ROBO_VAO ({"tra": giá trị} hoặc {"dung": true}: Robo đã dừng, chương trình thoát luôn).
#ifndef ROBO_PHIEU_LUU_H
#define ROBO_PHIEU_LUU_H

#include <cctype>
#include <cstdio>
#include <cstdlib>
#include <initializer_list>
#include <iostream>
#include <string>
#include <type_traits>
#include <vector>

namespace robo_phieu_luu {

struct GiaTri {
    enum Kieu { RONG, LOGIC, SO, CHU, DAY } kieu = RONG;
    bool logic = false;
    long long so = 0;
    double thuc = 0;
    bool laThuc = false;
    std::string chu;
    std::vector<GiaTri> day;

    operator int() const { return (int)laySo(); }
    operator long long() const { return laySo(); }
    operator long() const { return (long)laySo(); }
    operator double() const { return laThuc ? thuc : (double)laySo(); }
    operator bool() const { return kieu == LOGIC ? logic : kieu == SO ? so != 0 : kieu == CHU ? !chu.empty() : kieu == DAY ? !day.empty() : false; }
    operator std::string() const {
        if (kieu == CHU) return chu;
        sai("chuỗi (string)");
        return "";
    }
    operator char() const {
        if (kieu == CHU && chu.size() == 1) return chu[0];
        sai("ký tự (char)");
        return 0;
    }
    template <class T> operator std::vector<T>() const {
        if (kieu != DAY) sai("danh sách (vector)");
        std::vector<T> kq;
        for (const auto& x : day) kq.push_back((T)x);
        return kq;
    }
    std::size_t size() const { return kieu == DAY ? day.size() : kieu == CHU ? chu.size() : 0; }
    GiaTri operator[](std::size_t i) const {
        if ((kieu != DAY && kieu != CHU) || i >= day.size()) sai("danh sách đủ dài");
        return day[i];
    }
    // for (auto x : robo.doc_bang()): duyệt từng phần tử (chuỗi thì từng ký tự)
    std::vector<GiaTri>::const_iterator begin() const { return day.begin(); }
    std::vector<GiaTri>::const_iterator end() const { return day.end(); }

    long long laySo() const {
        if (kieu == SO) return laThuc ? (long long)thuc : so;
        if (kieu == LOGIC) return logic;
        sai("số (int)");
        return 0;
    }
    [[noreturn]] void sai(const char* can) const;
};

class Robo {
public:
    void di_len(int so_o = 1, int dong = __builtin_LINE()) { goiSo("di_len", so_o, dong); }
    void di_xuong(int so_o = 1, int dong = __builtin_LINE()) { goiSo("di_xuong", so_o, dong); }
    void di_trai(int so_o = 1, int dong = __builtin_LINE()) { goiSo("di_trai", so_o, dong); }
    void di_phai(int so_o = 1, int dong = __builtin_LINE()) { goiSo("di_phai", so_o, dong); }
    void nhat(int dong = __builtin_LINE()) { goi("nhat", "", dong); }
    void nhay(const std::string& huong, int dong = __builtin_LINE()) { goi("nhay", chuoi(huong), dong); }
    bool co_tuong(const std::string& huong, int dong = __builtin_LINE()) { return goi("co_tuong", chuoi(huong), dong); }
    bool co_bay(const std::string& huong, int dong = __builtin_LINE()) { return goi("co_bay", chuoi(huong), dong); }
    bool thay_da_quy(int dong = __builtin_LINE()) { return goi("thay_da_quy", "", dong); }
    bool den_dich(int dong = __builtin_LINE()) { return goi("den_dich", "", dong); }
    GiaTri doc_bang(int dong = __builtin_LINE()) { return goi("doc_bang", "", dong); }

    // vẽ tranh, kho hộp, quái tuần tra, nông trại
    void to_mau(const std::string& mau, int dong = __builtin_LINE()) { goi("to_mau", chuoi(mau), dong); }
    std::string mau_o(int dong = __builtin_LINE()) { return goi("mau_o", "", dong); }
    void nhac_hop(int dong = __builtin_LINE()) { goi("nhac_hop", "", dong); }
    void dat_hop(int dong = __builtin_LINE()) { goi("dat_hop", "", dong); }
    int xem_hop(int dong = __builtin_LINE()) { return goi("xem_hop", "", dong); }
    int so_hop(int dong = __builtin_LINE()) { return goi("so_hop", "", dong); }
    int dang_cam(int dong = __builtin_LINE()) { return goi("dang_cam", "", dong); }
    void doi(int dong = __builtin_LINE()) { goi("doi", "", dong); }
    bool co_quai(const std::string& huong, int dong = __builtin_LINE()) { return goi("co_quai", chuoi(huong), dong); }
    void gieo(int dong = __builtin_LINE()) { goi("gieo", "", dong); }
    void tuoi(int dong = __builtin_LINE()) { goi("tuoi", "", dong); }
    void thu_hoach(int dong = __builtin_LINE()) { goi("thu_hoach", "", dong); }
    int xem_dat(int dong = __builtin_LINE()) { return goi("xem_dat", "", dong); }

    // mọi kiểu số nguyên (int, long long, unsigned, size_t...): một mẫu để không mơ hồ giữa các kiểu
    template <class T, typename std::enable_if<std::is_integral<T>::value && !std::is_same<T, bool>::value && !std::is_same<T, char>::value, int>::type = 0>
    void mo_cua(T ma, int dong = __builtin_LINE()) { goi("mo_cua", std::to_string((long long)ma), dong); }
    void mo_cua(double ma, int dong = __builtin_LINE()) { goi("mo_cua", soThuc(ma), dong); }
    void mo_cua(float ma, int dong = __builtin_LINE()) { goi("mo_cua", soThuc(ma), dong); }
    // robo.mo_cua({1, 2, 3}), robo.mo_cua({"ab", "cd"})
    void mo_cua(std::initializer_list<long long> ma, int dong = __builtin_LINE()) { goi("mo_cua", json(std::vector<long long>(ma)), dong); }
    void mo_cua(std::initializer_list<const char*> ma, int dong = __builtin_LINE()) {
        std::vector<std::string> v(ma.begin(), ma.end());
        goi("mo_cua", json(v), dong);
    }
    void mo_cua(const std::string& ma, int dong = __builtin_LINE()) { goi("mo_cua", chuoi(ma), dong); }
    void mo_cua(const char* ma, int dong = __builtin_LINE()) { goi("mo_cua", chuoi(ma), dong); }
    void mo_cua(char ma, int dong = __builtin_LINE()) { goi("mo_cua", chuoi(std::string(1, ma)), dong); }
    void mo_cua(const GiaTri& ma, int dong = __builtin_LINE()) { goi("mo_cua", json(ma), dong); }
    template <class T> void mo_cua(const std::vector<T>& ma, int dong = __builtin_LINE()) { goi("mo_cua", json(ma), dong); }

private:
    std::FILE* ra_ = nullptr;
    std::FILE* vao_ = nullptr;

    void moOng() {
        if (ra_) return;
        const char* r = std::getenv("ROBO_RA");
        const char* v = std::getenv("ROBO_VAO");
        if (r) ra_ = fdopen(std::atoi(r), "w");
        if (v) vao_ = fdopen(std::atoi(v), "r");
        if (!ra_ || !vao_) {
            std::fprintf(stderr, "Chương trình này phải chạy trong trang Robo phiêu lưu (bấm Chạy hoặc Nộp).\n");
            std::exit(2);
        }
    }

    static std::string chuoi(const std::string& s) {
        std::string kq = "\"";
        for (unsigned char c : s) {
            if (c == '"' || c == '\\') { kq += '\\'; kq += (char)c; }
            else if (c == '\n') kq += "\\n";
            else if (c == '\t') kq += "\\t";
            else if (c == '\r') kq += "\\r";
            else if (c < 0x20) { char b[8]; std::snprintf(b, sizeof b, "\\u%04x", c); kq += b; }
            else kq += (char)c;
        }
        return kq + "\"";
    }
    static std::string soThuc(double x) {
        if (x == (double)(long long)x && x > -1e15 && x < 1e15) return std::to_string((long long)x);
        char b[64];
        std::snprintf(b, sizeof b, "%.17g", x);
        return b;
    }
    static std::string json(const GiaTri& g) {
        switch (g.kieu) {
            case GiaTri::LOGIC: return g.logic ? "true" : "false";
            case GiaTri::SO: return g.laThuc ? soThuc(g.thuc) : std::to_string(g.so);
            case GiaTri::CHU: return chuoi(g.chu);
            case GiaTri::DAY: {
                std::string s = "[";
                for (std::size_t i = 0; i < g.day.size(); i++) s += (i ? "," : "") + json(g.day[i]);
                return s + "]";
            }
            default: return "null";
        }
    }
    static std::string json(int x) { return std::to_string(x); }
    static std::string json(long x) { return std::to_string(x); }
    static std::string json(long long x) { return std::to_string(x); }
    static std::string json(double x) { return soThuc(x); }
    static std::string json(bool x) { return x ? "true" : "false"; }
    static std::string json(char x) { return chuoi(std::string(1, x)); }
    static std::string json(const std::string& x) { return chuoi(x); }
    static std::string json(const char* x) { return chuoi(x); }
    template <class T> static std::string json(const std::vector<T>& a) {
        std::string s = "[";
        for (std::size_t i = 0; i < a.size(); i++) s += (i ? "," : "") + json(a[i]);
        return s + "]";
    }

    // ---- đọc JSON trả lời (chỉ cần null, true/false, số, chuỗi, mảng, object một tầng)
    struct Doc {
        const std::string& s;
        std::size_t i = 0;
        void cach() { while (i < s.size() && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n')) i++; }
        GiaTri giaTri() {
            cach();
            GiaTri g;
            if (i >= s.size()) return g;
            char c = s[i];
            if (c == '"') {
                g.kieu = GiaTri::CHU;
                g.chu = chu();
                for (char k : g.chu) {   // để duyệt từng ký tự, lấy s[i]
                    GiaTri x;
                    x.kieu = GiaTri::CHU;
                    x.chu = std::string(1, k);
                    g.day.push_back(x);
                }
            }
            else if (c == '[') {
                g.kieu = GiaTri::DAY; i++; cach();
                if (i < s.size() && s[i] == ']') { i++; return g; }
                while (i < s.size()) {
                    g.day.push_back(giaTri()); cach();
                    if (i < s.size() && s[i] == ',') { i++; continue; }
                    if (i < s.size() && s[i] == ']') { i++; break; }
                    break;
                }
            } else if (c == '{') {   // không dùng tới: bỏ qua
                int sau = 0;
                for (; i < s.size(); i++) { if (s[i] == '{') sau++; else if (s[i] == '}' && --sau == 0) { i++; break; } }
            } else if (s.compare(i, 4, "true") == 0) { g.kieu = GiaTri::LOGIC; g.logic = true; i += 4; }
            else if (s.compare(i, 5, "false") == 0) { g.kieu = GiaTri::LOGIC; i += 5; }
            else if (s.compare(i, 4, "null") == 0) { i += 4; }
            else {
                std::size_t j = i;
                while (j < s.size() && (std::isdigit((unsigned char)s[j]) || s[j] == '-' || s[j] == '+' || s[j] == '.' || s[j] == 'e' || s[j] == 'E')) j++;
                std::string t = s.substr(i, j - i);
                i = j;
                g.kieu = GiaTri::SO;
                if (t.find_first_of(".eE") != std::string::npos) { g.laThuc = true; g.thuc = std::strtod(t.c_str(), nullptr); g.so = (long long)g.thuc; }
                else g.so = std::strtoll(t.c_str(), nullptr, 10);
            }
            return g;
        }
        std::string chu() {
            std::string kq;
            i++;
            while (i < s.size() && s[i] != '"') {
                char c = s[i++];
                if (c != '\\' || i >= s.size()) { kq += c; continue; }
                char e = s[i++];
                switch (e) {
                    case 'n': kq += '\n'; break;
                    case 't': kq += '\t'; break;
                    case 'r': kq += '\r'; break;
                    case 'b': kq += '\b'; break;
                    case 'f': kq += '\f'; break;
                    case 'u': {
                        unsigned m = (unsigned)std::strtoul(s.substr(i, 4).c_str(), nullptr, 16);
                        i += 4;
                        if (m >= 0xD800 && m < 0xDC00 && i + 6 <= s.size() && s[i] == '\\' && s[i + 1] == 'u') {
                            unsigned m2 = (unsigned)std::strtoul(s.substr(i + 2, 4).c_str(), nullptr, 16);
                            i += 6;
                            m = 0x10000 + ((m - 0xD800) << 10) + (m2 - 0xDC00);
                        }
                        if (m < 0x80) kq += (char)m;
                        else if (m < 0x800) { kq += (char)(0xC0 | (m >> 6)); kq += (char)(0x80 | (m & 0x3F)); }
                        else if (m < 0x10000) { kq += (char)(0xE0 | (m >> 12)); kq += (char)(0x80 | ((m >> 6) & 0x3F)); kq += (char)(0x80 | (m & 0x3F)); }
                        else { kq += (char)(0xF0 | (m >> 18)); kq += (char)(0x80 | ((m >> 12) & 0x3F)); kq += (char)(0x80 | ((m >> 6) & 0x3F)); kq += (char)(0x80 | (m & 0x3F)); }
                        break;
                    }
                    default: kq += e;
                }
            }
            i++;
            return kq;
        }
    };

    void goiSo(const char* ten, int so_o, int dong) { goi(ten, std::to_string(so_o), dong); }

    GiaTri goi(const char* ten, const std::string& doi, int dong) {
        moOng();
        std::cout.flush();
        std::fflush(stdout);
        std::string dongGui = std::string("{\"goi\":\"") + ten + "\",\"doi\":[" + doi + "],\"dong\":" + std::to_string(dong) + "}\n";
        std::fputs(dongGui.c_str(), ra_);
        std::fflush(ra_);
        std::string tl;
        int c;
        while ((c = std::fgetc(vao_)) != EOF && c != '\n') tl += (char)c;
        if (tl.empty()) dung();
        // {"tra": ...} hoặc {"dung": true}
        if (tl.find("\"dung\"") != std::string::npos && tl.find("\"tra\"") == std::string::npos) dung();
        std::size_t k = tl.find("\"tra\"");
        if (k == std::string::npos) dung();
        k = tl.find(':', k);
        Doc d{tl, k + 1};
        return d.giaTri();
    }

public:
    [[noreturn]] static void dung() {
        std::cout.flush();
        std::fflush(stdout);
        std::_Exit(0);
    }
};

[[noreturn]] inline void GiaTri::sai(const char* can) const {
    std::cout.flush();
    std::fflush(stdout);
    std::fprintf(stderr, "Giá trị đọc từ bảng không phải %s: em xem lại kiểu của biến nhé.\n", can);
    std::fflush(stderr);
    std::_Exit(3);
}

// ---- tính toán, so sánh, in thẳng giá trị đọc từ bảng: robo.doc_bang() * 2, x == 5, x == "+", cout << x
template <class T> using LaSo = typename std::enable_if<std::is_arithmetic<T>::value && !std::is_same<T, bool>::value, int>::type;
template <class T> using KetQuaSo = typename std::conditional<std::is_floating_point<T>::value, double, long long>::type;
#define ROBO_PHEP_TINH(op)                                                                                                   \
    template <class T, LaSo<T> = 0> KetQuaSo<T> operator op(const GiaTri& a, T b) { return (KetQuaSo<T>)(double)a op b; }    \
    template <class T, LaSo<T> = 0> KetQuaSo<T> operator op(T a, const GiaTri& b) { return a op (KetQuaSo<T>)(double)b; }    \
    inline long long operator op(const GiaTri& a, const GiaTri& b) { return (long long)a op (long long)b; }
ROBO_PHEP_TINH(+)
ROBO_PHEP_TINH(-)
ROBO_PHEP_TINH(*)
#undef ROBO_PHEP_TINH
template <class T, LaSo<T> = 0> KetQuaSo<T> operator/(const GiaTri& a, T b) { return (KetQuaSo<T>)(double)a / b; }
template <class T, LaSo<T> = 0> KetQuaSo<T> operator/(T a, const GiaTri& b) { return a / (KetQuaSo<T>)(double)b; }
inline long long operator/(const GiaTri& a, const GiaTri& b) { return (long long)a / (long long)b; }
template <class T, typename std::enable_if<std::is_integral<T>::value, int>::type = 0> long long operator%(const GiaTri& a, T b) { return (long long)a % b; }
template <class T, typename std::enable_if<std::is_integral<T>::value, int>::type = 0> long long operator%(T a, const GiaTri& b) { return a % (long long)b; }
inline long long operator%(const GiaTri& a, const GiaTri& b) { return (long long)a % (long long)b; }
#define ROBO_SO_SANH(op)                                                                                                     \
    template <class T, LaSo<T> = 0> bool operator op(const GiaTri& a, T b) { return (double)a op (double)b; }                \
    template <class T, LaSo<T> = 0> bool operator op(T a, const GiaTri& b) { return (double)a op (double)b; }                \
    inline bool operator op(const GiaTri& a, const std::string& b) { return (std::string)a op b; }                          \
    inline bool operator op(const std::string& a, const GiaTri& b) { return a op (std::string)b; }                          \
    inline bool operator op(const GiaTri& a, const char* b) { return (std::string)a op std::string(b); }                    \
    inline bool operator op(const char* a, const GiaTri& b) { return std::string(a) op (std::string)b; }
ROBO_SO_SANH(==)
ROBO_SO_SANH(!=)
ROBO_SO_SANH(<)
ROBO_SO_SANH(>)
ROBO_SO_SANH(<=)
ROBO_SO_SANH(>=)
#undef ROBO_SO_SANH
inline std::ostream& operator<<(std::ostream& ra, const GiaTri& g) {
    switch (g.kieu) {
        case GiaTri::LOGIC: return ra << (g.logic ? "true" : "false");
        case GiaTri::SO: return g.laThuc ? ra << g.thuc : ra << g.so;
        case GiaTri::CHU: return ra << g.chu;
        case GiaTri::DAY: {
            ra << "[";
            for (std::size_t i = 0; i < g.day.size(); i++) ra << (i ? ", " : "") << g.day[i];
            return ra << "]";
        }
        default: return ra << "null";
    }
}

// Chương trình có bị lỗi giữa chừng thì những dòng đã in ra vẫn hiện (in ra theo từng dòng).
struct KhoiDong {
    KhoiDong() { std::setvbuf(stdout, nullptr, _IOLBF, 0); }
};
static KhoiDong khoiDong;

}  // namespace robo_phieu_luu

using robo_phieu_luu::GiaTri;
using robo_phieu_luu::Robo;
static Robo robo;

#endif
