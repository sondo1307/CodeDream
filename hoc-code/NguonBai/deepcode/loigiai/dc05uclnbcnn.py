a = int(input())
b = int(input())
tich = a * b
while b != 0:
    a, b = b, a % b
print("UCLN =", a)
print("BCNN =", tich // a)
