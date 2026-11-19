def tong_uoc(n):
    tong = 0
    for i in range(1, n):
        if n % i == 0:
            tong += i
    return tong
def la_hoan_hao(n):
    return n > 1 and tong_uoc(n) == n
n = int(input())
ket_qua = []
for x in range(1, n + 1):
    if la_hoan_hao(x):
        ket_qua.append(str(x))
if len(ket_qua) == 0:
    print("Khong co")
else:
    print(" ".join(ket_qua))
