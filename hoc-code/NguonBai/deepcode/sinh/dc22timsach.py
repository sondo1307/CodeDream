import json, random
random.seed(2204)

def fmt(titles, kw):
    return f"{len(titles)}\n" + "".join(t + "\n" for t in titles) + kw + "\n"

kho = ["Doraemon tap 1", "Doraemon tap 2", "Conan tap 5", "Hoc Python", "Python nang cao",
       "Toan lop 6", "Tieng Anh lop 6", "Harry Potter va hon da phu thuy", "De Men phieu luu ky",
       "Khoa hoc vui", "Lap trinh Scratch", "Truyen co tich Viet Nam", "Than dong dat Viet",
       "Vu tru ky thu", "Bi mat cua nuoc", "Kinh van hoa", "Toi thay hoa vang tren co xanh",
       "Cho toi xin mot ve di tuoi tho", "Hoang tu be", "Python cung DeepCode",
       "Atlas dong vat", "Lich su Viet Nam bang tranh", "Sherlock Holmes", "Tu dien Anh Viet"]

out = [
    fmt(["Hoang tu be"], "hoang tu be"),            # 1 sách, khớp cả tên
    fmt(["Hoang tu be"], "x"),                      # 1 sách, không khớp
    fmt(["Doraemon tap 1", "Doraemon tap 2", "Conan tap 5"], "TAP"),   # tất cả khớp
    fmt(["Doraemon tap 1", "Doraemon tap 2", "Conan tap 5"], "tap 2"), # từ khóa có dấu cách
    fmt(["Hoc Python", "Lap trinh Scratch", "Python cung DeepCode"], "pYtHoN"),
    fmt(["Toan lop 6", "Tieng Anh lop 6", "Khoa hoc vui"], "6"),
    fmt(["Khoa hoc vui", "Vu tru ky thu"], "Khoa hoc vui nhon"),     # từ khóa dài hơn tên
    fmt(["Doraemon tap 1", "Doraemon tap 1"], "doraemon"),          # tên trùng nhau
    fmt(["Sherlock Holmes", "Atlas dong vat", "Lich su Viet Nam bang tranh"], "a"),
    fmt(["Bi mat cua nuoc", "Kinh van hoa"], "nuocc"),
    fmt(kho, "viet"),
    fmt(kho, "zzz"),
]
big = [random.choice(kho) + " " + str(random.randint(1, 50)) for _ in range(100)]
out.append(fmt(big, "PYTHON"))
out.append(fmt(big, "tap"))
big2 = [f"Truyen tranh so {i}" for i in range(1, 101)]
out.append(fmt(big2, "so 1"))
seen = set(out) | {"4\nDoraemon tap 1\nHoc Python\nPython nang cao\nToan lop 6\nPYTHON\n",
                   "2\nDoraemon tap 1\nConan tap 5\nharry\n"}
kws = ["python", "TAP", "lop", "an", "Viet", "ky", "hoa", "de", "Holmes", "xyz", "o"]
while len(out) < 19:
    titles = random.sample(kho, random.randint(3, 12))
    s = fmt(titles, random.choice(kws))
    if s not in seen:
        seen.add(s); out.append(s)
print(json.dumps(out))
