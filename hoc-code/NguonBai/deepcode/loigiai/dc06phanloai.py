cau = input().lower()
if "xin chao" in cau or "hello" in cau:
    print("Chao hoi")
elif "game" in cau and "python" in cau:
    print("Lam game")
elif "game" in cau:
    print("Giai tri")
elif "python" in cau or "lap trinh" in cau:
    print("Lap trinh")
elif "bai tap" in cau or "hoc" in cau:
    print("Hoc tap")
else:
    print("Khong ro")
