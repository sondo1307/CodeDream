def xep_loai(diem):
    if diem >= 8:
        return "Gioi"
    elif diem >= 6.5:
        return "Kha"
    elif diem >= 5:
        return "Trung binh"
    else:
        return "Yeu"
n = int(input())
for i in range(n):
    ten, diem = input().split()
    print(ten + ": " + xep_loai(float(diem)))
