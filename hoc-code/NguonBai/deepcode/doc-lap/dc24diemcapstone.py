tong = 0
for _ in range(6):
    tong += int(input().strip())
print("Tong: " + str(tong) + "/100")
if tong >= 85:
    print("Xuat sac")
elif tong >= 70:
    print("Gioi")
elif tong >= 50:
    print("Dat")
else:
    print("Can co gang")
