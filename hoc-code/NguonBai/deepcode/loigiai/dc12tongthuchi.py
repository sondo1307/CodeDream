n = int(input())
tong_thu = 0
tong_chi = 0
for i in range(n):
    loai, tien = input().split()
    if loai == "THU":
        tong_thu += int(tien)
    else:
        tong_chi += int(tien)
print("Tong thu:", tong_thu)
print("Tong chi:", tong_chi)
print("So du:", tong_thu - tong_chi)
