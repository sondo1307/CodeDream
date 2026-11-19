import sys
d = list(map(int, sys.stdin.read().split()))[:5]
t = sum(d)
print(f"Tong diem: {t}")
if t >= 20:
    print("DE TAI TOT")
elif t >= 15:
    print("CAN DIEU CHINH")
else:
    print("CHON Y TUONG KHAC")
