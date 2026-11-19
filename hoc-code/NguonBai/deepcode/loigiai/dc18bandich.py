class Enemy:
    def __init__(self, so, x, y, w, h):
        self.so = so
        self.x = x
        self.y = y
        self.w = w
        self.h = h
    def nam_tren_cot(self, c):
        return self.x <= c < self.x + self.w
    def bottom(self):
        return self.y + self.h
n = int(input())
enemies = []
for i in range(n):
    x, y, w, h = map(int, input().split())
    enemies.append(Enemy(i + 1, x, y, w, h))
m = int(input())
cot = list(map(int, input().split()))
diem = 0
for c in cot:
    trung = None
    for e in enemies:
        if e.nam_tren_cot(c):
            if trung is None or e.bottom() > trung.bottom():
                trung = e
    if trung is None:
        print("Truot")
    else:
        print("Trung quai", trung.so)
        enemies.remove(trung)
        diem += 10
print("Diem:", diem)
