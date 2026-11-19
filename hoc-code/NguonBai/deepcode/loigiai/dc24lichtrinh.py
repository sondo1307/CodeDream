h, m = map(int, input().split(":"))
n = int(input())
bat_dau = h * 60 + m
def dinh_dang(phut):
    return f"{phut // 60:02d}:{phut % 60:02d}"
for i in range(n):
    ten = input()
    ket_thuc = bat_dau + 7
    print(f"{dinh_dang(bat_dau)}-{dinh_dang(ket_thuc)} {ten}")
    bat_dau = ket_thuc + 2
