class Player:
    def __init__(self, x, y, speed):
        self.x = x
        self.y = y
        self.speed = speed
    def move(self, dx, dy, max_x, max_y):
        self.x = min(max(self.x + dx * self.speed, 0), max_x)
        self.y = min(max(self.y + dy * self.speed, 0), max_y)
W, H, w, h = map(int, input().split())
x, y, speed = map(int, input().split())
keys = input().strip()
p = Player(x, y, speed)
huong = {"L": (-1, 0), "R": (1, 0), "U": (0, -1), "D": (0, 1)}
for k in keys:
    dx, dy = huong[k]
    p.move(dx, dy, W - w, H - h)
print(p.x, p.y)
