// Thư viện Robo phiêu lưu cho Go. Máy chủ tự thêm file này khi biên dịch (go build -o main main.go robo.go): em
// không cần import gì cho Robo, cứ dùng biến `robo` có sẵn trong func main():
//
//	robo.di_phai(2)                  x := robo.doc_bang().So()
//	if robo.co_tuong("phai") { ... }  robo.mo_cua(x * 2)
//	robo.to_mau("do")   robo.nhac_hop()   robo.doi()   robo.gieo()   (kiểu chơi vẽ tranh, kho hộp, quái, nông trại)
//
// Lệnh hỏi của các kiểu chơi mới trả về thẳng kiểu Go: mau_o() string; xem_hop(), so_hop(), dang_cam(), xem_dat() int;
// co_quai(huong) bool.
//
// doc_bang() trả về một GiaTri. Lấy ra đúng kiểu bằng:
//
//	.So() int            .Chu() string          .Day() []int
//	.MaTran() [][]int    .DayChu() []string     .SoThuc() float64
//
// mo_cua(ma) nhận số (int), chuỗi (string), mảng số ([]int), hoặc chính GiaTri vừa đọc.
// In ra màn hình bằng fmt.Println như bình thường (nhớ import "fmt" trong main.go).
//
// Cách chạy: mỗi lệnh gửi một dòng JSON {"goi","doi","dong"} cho luật chơi qua ống dẫn ROBO_RA, rồi chờ trả lời một dòng
// JSON từ ống dẫn ROBO_VAO ({"tra": giá trị} hoặc {"dung": true}: Robo đã dừng, chương trình thoát luôn với mã 0).
// fmt.Print* của Go ghi thẳng ra stdout (không có bộ đệm) nên dòng in ra luôn tới trước lệnh Robo kế tiếp.
// Trong file này chỉ có các tên toàn cục robo, Robo, GiaTri; mọi tên khác bắt đầu bằng roboNoi_ để không trùng tên
// với code của em.
package main

import (
	"bufio"
	"bytes"
	"encoding/json"
	"fmt"
	"math"
	"os"
	"path/filepath"
	"reflect"
	"runtime"
	"strconv"
	"strings"
	"sync"
)

// Robo là kiểu của biến robo. Em chỉ cần dùng biến robo có sẵn.
type Robo struct{}

// robo: Robo của em.
var robo = &Robo{}

// GiaTri: giá trị đọc từ bảng. Dùng .So(), .Chu(), .Day(), .MaTran(), .DayChu() để lấy ra đúng kiểu.
type GiaTri struct {
	roboNoi_v any
}

var (
	roboNoi_khoa sync.Mutex
	roboNoi_ra   *os.File
	roboNoi_vao  *bufio.Reader
)

// ------------------------------------------------------------------ 12 lệnh cơ bản của Robo

func (r *Robo) di_len(so_o ...int)   { roboNoi_di("di_len", so_o) }
func (r *Robo) di_xuong(so_o ...int) { roboNoi_di("di_xuong", so_o) }
func (r *Robo) di_trai(so_o ...int)  { roboNoi_di("di_trai", so_o) }
func (r *Robo) di_phai(so_o ...int)  { roboNoi_di("di_phai", so_o) }

func (r *Robo) nhat()             { roboNoi_goi("nhat") }
func (r *Robo) nhay(huong string) { roboNoi_goi("nhay", huong) }
func (r *Robo) co_tuong(huong string) bool {
	return roboNoi_logic("co_tuong", roboNoi_goi("co_tuong", huong))
}
func (r *Robo) co_bay(huong string) bool {
	return roboNoi_logic("co_bay", roboNoi_goi("co_bay", huong))
}
func (r *Robo) thay_da_quy() bool { return roboNoi_logic("thay_da_quy", roboNoi_goi("thay_da_quy")) }
func (r *Robo) den_dich() bool    { return roboNoi_logic("den_dich", roboNoi_goi("den_dich")) }
func (r *Robo) doc_bang() GiaTri  { return GiaTri{roboNoi_goi("doc_bang")} }

// mo_cua(ma): ma là số, chuỗi, mảng số (hoặc mảng chuỗi, mảng 2 chiều) hay GiaTri đọc từ bảng.
func (r *Robo) mo_cua(ma any) {
	if g, ok := ma.(GiaTri); ok {
		ma = g.roboNoi_v
	} else if g, ok := ma.(*GiaTri); ok && g != nil {
		ma = g.roboNoi_v
	}
	if ly_do := roboNoi_kiemMa(reflect.ValueOf(ma)); ly_do != "" {
		roboNoi_sai(fmt.Sprintf("robo.mo_cua() chỉ nhận số, chuỗi hoặc mảng số, nhưng em đưa vào %s.", ly_do))
	}
	roboNoi_goi("mo_cua", ma)
}

// ------------------------------------------------------------------ vẽ tranh, kho hộp, quái tuần tra, nông trại

// to_mau(mau): tô ô đang đứng, mau là "do", "cam", "vang", "xanh", "lam", "tim", "hong", "nau", "den", "trang".
func (r *Robo) to_mau(mau string) { roboNoi_goi("to_mau", mau) }

// mau_o: màu ô đang đứng ("" nếu chưa tô).
func (r *Robo) mau_o() string { return roboNoi_chuoi("mau_o", roboNoi_goi("mau_o")) }

func (r *Robo) nhac_hop() { roboNoi_goi("nhac_hop") }
func (r *Robo) dat_hop()  { roboNoi_goi("dat_hop") }

// xem_hop: số trên hộp trên cùng của ô đang đứng (0 nếu không có hộp).
func (r *Robo) xem_hop() int { return roboNoi_soNguyen("xem_hop", roboNoi_goi("xem_hop")) }

// so_hop: số hộp trong chồng ở ô đang đứng.
func (r *Robo) so_hop() int { return roboNoi_soNguyen("so_hop", roboNoi_goi("so_hop")) }

// dang_cam: số trên hộp Robo đang cầm (0 nếu tay không).
func (r *Robo) dang_cam() int { return roboNoi_soNguyen("dang_cam", roboNoi_goi("dang_cam")) }

// doi: đứng chờ 1 bước (quái vẫn đi).
func (r *Robo) doi() { roboNoi_goi("doi") }
func (r *Robo) co_quai(huong string) bool {
	return roboNoi_logic("co_quai", roboNoi_goi("co_quai", huong))
}

func (r *Robo) gieo()      { roboNoi_goi("gieo") }
func (r *Robo) tuoi()      { roboNoi_goi("tuoi") }
func (r *Robo) thu_hoach() { roboNoi_goi("thu_hoach") }

// xem_dat: -2 không phải đất trồng, -1 đất trống, k >= 0 số lần còn phải tưới (0 = cây đã chín).
func (r *Robo) xem_dat() int { return roboNoi_soNguyen("xem_dat", roboNoi_goi("xem_dat")) }

// ------------------------------------------------------------------ lấy giá trị bảng ra đúng kiểu

// So: giá trị bảng là một số nguyên, ví dụ 17.
func (g GiaTri) So() int { return roboNoi_so(g.roboNoi_v, "", g.roboNoi_v) }

// SoThuc: giá trị bảng là một số (có thể có phần thập phân), ví dụ 2.5.
func (g GiaTri) SoThuc() float64 {
	n, ok := g.roboNoi_v.(json.Number)
	if !ok {
		roboNoi_saiKieu(g.roboNoi_v, "", "một số", g.roboNoi_v)
	}
	f, _ := n.Float64()
	return f
}

// Chu: giá trị bảng là một chuỗi, ví dụ "+" hay "7 2 9".
func (g GiaTri) Chu() string { return roboNoi_chu(g.roboNoi_v, "", g.roboNoi_v) }

// Day: giá trị bảng là một mảng số, ví dụ [2, 1].
func (g GiaTri) Day() []int {
	ds := roboNoi_mang(g.roboNoi_v, "", "một mảng số", g.roboNoi_v)
	kq := make([]int, len(ds))
	for i, x := range ds {
		kq[i] = roboNoi_so(x, fmt.Sprintf("[%d]", i), g.roboNoi_v)
	}
	return kq
}

// MaTran: giá trị bảng là một mảng 2 chiều số, ví dụ [[4, 7, 1], [9, 2, 6]].
func (g GiaTri) MaTran() [][]int {
	ds := roboNoi_mang(g.roboNoi_v, "", "một mảng 2 chiều số", g.roboNoi_v)
	kq := make([][]int, len(ds))
	for i, hang := range ds {
		h := roboNoi_mang(hang, fmt.Sprintf("[%d]", i), "một mảng số", g.roboNoi_v)
		kq[i] = make([]int, len(h))
		for j, x := range h {
			kq[i][j] = roboNoi_so(x, fmt.Sprintf("[%d][%d]", i, j), g.roboNoi_v)
		}
	}
	return kq
}

// DayChu: giá trị bảng là một mảng chuỗi, ví dụ ["len", "phai"].
func (g GiaTri) DayChu() []string {
	ds := roboNoi_mang(g.roboNoi_v, "", "một mảng chuỗi", g.roboNoi_v)
	kq := make([]string, len(ds))
	for i, x := range ds {
		kq[i] = roboNoi_chu(x, fmt.Sprintf("[%d]", i), g.roboNoi_v)
	}
	return kq
}

// String: fmt.Println(giá trị) in ra giống kiểu Go, ví dụ 17, abc, [2 1], [[4 7 1] [9 2 6]].
func (g GiaTri) String() string { return roboNoi_inRa(g.roboNoi_v) }

// MarshalJSON: để GiaTri gửi đi được như giá trị gốc.
func (g GiaTri) MarshalJSON() ([]byte, error) { return json.Marshal(g.roboNoi_v) }

// ------------------------------------------------------------------ bên trong thư viện

func roboNoi_inRa(v any) string {
	switch x := v.(type) {
	case nil:
		return "<rỗng>"
	case json.Number:
		return x.String()
	case string:
		return x
	case bool:
		return strconv.FormatBool(x)
	case []any:
		phan := make([]string, len(x))
		for i, p := range x {
			phan[i] = roboNoi_inRa(p)
		}
		return "[" + strings.Join(phan, " ") + "]"
	}
	return fmt.Sprint(v)
}

func roboNoi_tenKieu(v any) string {
	switch x := v.(type) {
	case nil:
		return "giá trị rỗng"
	case json.Number:
		return "số " + x.String()
	case string:
		return strconv.Quote(x)
	case bool:
		return "giá trị đúng/sai"
	case []any:
		if len(x) > 0 {
			if _, ok := x[0].([]any); ok {
				return "mảng 2 chiều " + roboNoi_inRa(x)
			}
		}
		s := roboNoi_inRa(x)
		if len(s) > 60 {
			s = s[:60] + "…"
		}
		return "mảng " + s
	}
	return fmt.Sprintf("%T", v)
}

// Gợi ý hàm đúng theo kiểu thật của giá trị.
func roboNoi_goiY(v any) string {
	switch x := v.(type) {
	case json.Number:
		if _, err := x.Int64(); err != nil {
			return ".SoThuc()"
		}
		return ".So()"
	case string:
		return ".Chu()"
	case []any:
		if len(x) > 0 {
			if _, ok := x[0].([]any); ok {
				return ".MaTran()"
			}
			if _, ok := x[0].(string); ok {
				return ".DayChu()"
			}
		}
		return ".Day()"
	}
	return ""
}

// roboNoi_saiKieu: v (phần cho của giá trị bảng goc) không đúng kiểu can: báo lỗi, gợi ý hàm hợp với goc.
func roboNoi_saiKieu(v any, cho string, can string, goc any) {
	noi := "Giá trị đọc từ bảng"
	if cho != "" {
		noi = "Phần " + cho + " của giá trị đọc từ bảng"
	}
	tb := fmt.Sprintf("%s là %s, không phải %s.", noi, roboNoi_tenKieu(v), can)
	if goi := roboNoi_goiY(goc); goi != "" {
		tb += " Em thử dùng " + goi + " nhé."
	} else {
		tb += " Em xem lại kiểu của biến nhé."
	}
	roboNoi_sai(tb)
}

func roboNoi_so(v any, cho string, goc any) int {
	n, ok := v.(json.Number)
	if !ok {
		roboNoi_saiKieu(v, cho, "một số", goc)
	}
	if i, err := n.Int64(); err == nil {
		return int(i)
	}
	f, err := n.Float64()
	if err == nil && f == math.Trunc(f) && math.Abs(f) < 1e18 {
		return int(f)
	}
	roboNoi_saiKieu(v, cho, "số nguyên (có phần thập phân)", goc)
	return 0
}

func roboNoi_chu(v any, cho string, goc any) string {
	s, ok := v.(string)
	if !ok {
		roboNoi_saiKieu(v, cho, "một chuỗi", goc)
	}
	return s
}

func roboNoi_mang(v any, cho string, can string, goc any) []any {
	ds, ok := v.([]any)
	if !ok {
		roboNoi_saiKieu(v, cho, can, goc)
	}
	return ds
}

func roboNoi_logic(ten string, v any) bool {
	b, ok := v.(bool)
	if !ok {
		roboNoi_sai(fmt.Sprintf("robo.%s() trả về giá trị lạ.", ten))
	}
	return b
}

func roboNoi_soNguyen(ten string, v any) int {
	n, ok := v.(json.Number)
	if ok {
		if i, err := n.Int64(); err == nil {
			return int(i)
		}
	}
	roboNoi_sai(fmt.Sprintf("robo.%s() trả về giá trị lạ.", ten))
	return 0
}

func roboNoi_chuoi(ten string, v any) string {
	s, ok := v.(string)
	if !ok {
		roboNoi_sai(fmt.Sprintf("robo.%s() trả về giá trị lạ.", ten))
	}
	return s
}

// roboNoi_kiemMa: "" nếu ma gửi được (số, chuỗi, hoặc mảng của chúng), không thì mô tả thứ em đưa vào.
func roboNoi_kiemMa(v reflect.Value) string {
	if !v.IsValid() {
		return "giá trị rỗng (nil)"
	}
	switch v.Kind() {
	case reflect.Int, reflect.Int8, reflect.Int16, reflect.Int32, reflect.Int64,
		reflect.Uint, reflect.Uint8, reflect.Uint16, reflect.Uint32, reflect.Uint64, reflect.String:
		return ""
	case reflect.Float32, reflect.Float64:
		f := v.Float()
		if math.IsNaN(f) || math.IsInf(f, 0) {
			return "một số không hợp lệ"
		}
		return ""
	case reflect.Bool:
		return "giá trị đúng/sai (bool)"
	case reflect.Slice, reflect.Array:
		if v.Kind() == reflect.Slice && v.IsNil() {
			return "mảng rỗng (nil)"
		}
		for i := 0; i < v.Len(); i++ {
			if l := roboNoi_kiemMa(v.Index(i)); l != "" {
				return "mảng có " + l
			}
		}
		return ""
	case reflect.Interface, reflect.Pointer:
		if v.IsNil() {
			return "giá trị rỗng (nil)"
		}
		return roboNoi_kiemMa(v.Elem())
	}
	return fmt.Sprintf("kiểu %s", v.Type())
}

// roboNoi_dong: số dòng trong main.go của lệnh robo đang chạy (0 nếu không tìm thấy).
func roboNoi_dong() int {
	pc := make([]uintptr, 64)
	n := runtime.Callers(2, pc)
	khung := runtime.CallersFrames(pc[:n])
	for {
		k, con := khung.Next()
		if filepath.Base(k.File) == "main.go" {
			return k.Line
		}
		if !con {
			return 0
		}
	}
}

// roboNoi_sai: in lỗi tiếng Việt ra stderr rồi thoát mã 3 (luật chơi đọc "main.go:<dòng>" để biết dòng lỗi).
func roboNoi_sai(tb string) {
	if d := roboNoi_dong(); d > 0 {
		tb = fmt.Sprintf("%s (main.go:%d)", tb, d)
	}
	fmt.Fprintln(os.Stderr, tb)
	os.Exit(3)
}

func roboNoi_moOng() {
	if roboNoi_ra != nil {
		return
	}
	ra, err1 := strconv.Atoi(os.Getenv("ROBO_RA"))
	vao, err2 := strconv.Atoi(os.Getenv("ROBO_VAO"))
	if err1 != nil || err2 != nil {
		fmt.Fprintln(os.Stderr, "Chương trình Robo phải chạy trên trang Robo phiêu lưu (thiếu ROBO_RA, ROBO_VAO).")
		os.Exit(2)
	}
	roboNoi_ra = os.NewFile(uintptr(ra), "robo-ra")
	roboNoi_vao = bufio.NewReader(os.NewFile(uintptr(vao), "robo-vao"))
}

func roboNoi_dung() {
	os.Stdout.Sync() // stdout của Go không có bộ đệm; Sync chỉ để chắc chắn
	os.Exit(0)
}

func roboNoi_di(ten string, so_o []int) {
	doi := make([]any, len(so_o))
	for i, x := range so_o {
		doi[i] = x
	}
	roboNoi_goi(ten, doi...)
}

// roboNoi_goi gửi một lệnh, chờ trả lời và trả về giá trị "tra" (đã giải JSON, số giữ dạng json.Number).
func roboNoi_goi(ten string, doi ...any) any {
	dong := roboNoi_dong()
	roboNoi_khoa.Lock()
	defer roboNoi_khoa.Unlock()
	roboNoi_moOng()
	if doi == nil {
		doi = []any{}
	}
	gui, err := json.Marshal(map[string]any{"goi": ten, "doi": doi, "dong": dong})
	if err != nil {
		roboNoi_sai(fmt.Sprintf("Không gửi được lệnh robo.%s(): %v", ten, err))
	}
	os.Stdout.Sync()
	if _, err := roboNoi_ra.Write(append(gui, '\n')); err != nil {
		roboNoi_dung()
	}
	tl, err := roboNoi_vao.ReadBytes('\n')
	if len(bytes.TrimSpace(tl)) == 0 {
		roboNoi_dung() // hết dòng (EOF): luật chơi đã đóng ống, dừng luôn
	}
	var m map[string]json.RawMessage
	if json.Unmarshal(tl, &m) != nil {
		roboNoi_dung()
	}
	raw, co := m["tra"]
	if !co {
		roboNoi_dung() // {"dung": true}
	}
	d := json.NewDecoder(bytes.NewReader(raw))
	d.UseNumber()
	var v any
	if d.Decode(&v) != nil {
		roboNoi_dung()
	}
	return v
}
