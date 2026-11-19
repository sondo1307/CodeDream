n = int(input())
KW = ("password", "token", "api_key", "mat_khau")
ds = []
for k in range(1, n + 1):
    line = input().lower()
    for w in KW:
        p = line.find(w)
        if p != -1 and "=" in line[p + len(w):]:
            ds.append(k)
            break
if ds:
    for k in ds:
        print("Dong " + str(k) + ": CANH BAO")
    print("Tong: " + str(len(ds)) + " dong nguy hiem")
else:
    print("AN TOAN")
