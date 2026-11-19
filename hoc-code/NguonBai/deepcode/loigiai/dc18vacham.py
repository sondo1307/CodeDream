x1, y1, w1, h1 = map(int, input().split())
x2, y2, w2, h2 = map(int, input().split())
if x1 < x2 + w2 and x2 < x1 + w1 and y1 < y2 + h2 and y2 < y1 + h1:
    print("VA CHAM")
else:
    print("KHONG VA CHAM")
