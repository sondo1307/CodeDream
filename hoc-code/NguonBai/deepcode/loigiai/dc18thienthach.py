class Enemy:
    def __init__(self, y, v):
        self.y = y
        self.v = v
    def update(self):
        self.y += self.v
H, t = map(int, input().split())
n = int(input())
enemies = []
for i in range(n):
    y, v = map(int, input().split())
    enemies.append(Enemy(y, v))
for frame in range(t):
    for e in enemies:
        e.update()
con = 0
for e in enemies:
    if e.y < H:
        con += 1
print("Con lai:", con)
print("Roi khoi:", n - con)
