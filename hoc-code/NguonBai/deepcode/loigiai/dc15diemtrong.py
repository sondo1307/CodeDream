x, y, w, h = map(int, input().split())
px, py = map(int, input().split())
if x <= px < x + w and y <= py < y + h:
    print("TRUNG")
else:
    print("TRUOT")
