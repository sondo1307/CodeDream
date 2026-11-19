def xep_loai(diem):
    if diem >= 8:
        return "Gioi"
    if diem >= 6.5:
        return "Kha"
    if diem >= 5:
        return "Trung binh"
    return "Yeu"


n = int(input().strip())
for _ in range(n):
    parts = input().split()
    ten = parts[0]
    diem = float(parts[1])
    print(ten + ": " + xep_loai(diem))
