import sys
a, b, c = map(int, sys.stdin.read().split()[:3])
if a + b + c >= 12:
    if a > 4 and b > 4 and c > 4:
        print("Gioi")
    else:
        print("Trung binh")
else:
    print("Truot")
