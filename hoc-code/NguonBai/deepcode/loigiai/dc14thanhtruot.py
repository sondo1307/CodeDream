H, h, y, speed = map(int, input().split())
log = input()
touch = 0
for c in log:
    if c == "W":
        y -= speed
    elif c == "S":
        y += speed
    y = max(0, min(H - h, y))
    if y == 0 or y == H - h:
        touch += 1
print("Vi tri cuoi:", y)
print("So khung cham bien:", touch)
