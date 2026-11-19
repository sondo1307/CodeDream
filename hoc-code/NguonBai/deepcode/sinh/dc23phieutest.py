import json, random
random.seed(2305)
TEN = ["them_diem", "xoa_diem", "trung_binh", "trung_binh_rong", "tim_kiem", "xep_loai",
       "dem_gioi", "max_diem", "min_diem", "sap_xep", "doc_file", "ghi_file", "dang_nhap"]
GT = ["OK", "0", "1", "2", "10", "Gioi", "Kha", "True", "False", "None", "8.5", "ZeroDivisionError", "Khong co"]
def dong(ten, dat):
    m = random.choice(GT)
    t = m if dat else random.choice([g for g in GT if g != m])
    if random.random() < 0.3:
        t = " " * random.randint(1, 2) + t
    if random.random() < 0.3:
        m = m + " " * random.randint(1, 2)
    return f"{ten};{m};{t}"
def test(n, p_dat):
    lines = [dong(f"{random.choice(TEN)}_{i+1}", random.random() < p_dat) for i in range(n)]
    return f"{n}\n" + "\n".join(lines) + "\n"
ds = [
    "1\nthem_diem;OK;OK\n",
    "1\nthem_diem;OK;ok\n",
    "1\ntrung_binh; 8.5 ;8.5\n",
    "2\na;1;1\nb;2;2\n",
    "2\na;1;2\nb;2;1\n",
    "3\ndem_gioi;3;3\nmax_diem;10;9\nmin_diem;0; 0\n",
    "3\nxep_loai;Gioi;Gioi \nxep_loai_2;Kha;Kha  \ntim_kiem;Khong co;Khong  co\n",
]
for n, p in [(5, 1.0), (6, 0.5), (8, 0.0), (10, 0.7), (20, 0.5), (30, 0.9), (50, 1.0), (50, 0.5), (50, 0.0), (40, 0.95)]:
    ds.append(test(n, p))
print(json.dumps(ds))
