import sys
a = list(map(int, sys.stdin.read().split()))
x1, y1, w1, h1, x2, y2, w2, h2 = a[:8]
if x1 < x2 + w2 and x2 < x1 + w1 and y1 < y2 + h2 and y2 < y1 + h1:
    print("VA CHAM")
else:
    print("KHONG VA CHAM")
