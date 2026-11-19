n = int(input())
tu_khoa = ["password", "token", "api_key", "mat_khau"]
nguy_hiem = []
for k in range(1, n + 1):
    dong = input().lower()
    for tk in tu_khoa:
        vi_tri = dong.find(tk)
        if vi_tri != -1 and "=" in dong[vi_tri:]:
            nguy_hiem.append(k)
            break
if len(nguy_hiem) == 0:
    print("AN TOAN")
else:
    for k in nguy_hiem:
        print("Dong " + str(k) + ": CANH BAO")
    print("Tong: " + str(len(nguy_hiem)) + " dong nguy hiem")
