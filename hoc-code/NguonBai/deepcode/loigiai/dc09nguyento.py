def la_nguyen_to(n):
    if n < 2:
        return False
    for i in range(2, n):
        if n % i == 0:
            return False
    return True
a = int(input())
b = int(input())
ket_qua = []
for x in range(a, b + 1):
    if la_nguyen_to(x):
        ket_qua.append(str(x))
if len(ket_qua) == 0:
    print("Khong co")
else:
    print(" ".join(ket_qua))
