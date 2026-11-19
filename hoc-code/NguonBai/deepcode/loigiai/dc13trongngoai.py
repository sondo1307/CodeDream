w, h = input().split()
x, y = input().split()
w = int(w)
h = int(h)
x = int(x)
y = int(y)
if 0 <= x < w and 0 <= y < h:
    print("TRONG")
else:
    print("NGOAI")
