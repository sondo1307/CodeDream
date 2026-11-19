a = int(input())
b = int(input())
x, y = a, b
while y:
    x, y = y, x % y
print("UCLN = " + str(x))
print("BCNN = " + str(a // x * b))
