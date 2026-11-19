scores = input().split()
total = 0
for s in scores:
    total += int(s)
print("Tong diem:", total)
if total >= 20:
    print("DE TAI TOT")
elif total >= 15:
    print("CAN DIEU CHINH")
else:
    print("CHON Y TUONG KHAC")
