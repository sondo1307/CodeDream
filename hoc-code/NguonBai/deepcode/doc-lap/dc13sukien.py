import sys
lines = sys.stdin.read().split("\n")
n = int(lines[0].strip())
running = True
frames = 0
events = 0
for i in range(1, n + 1):
    line = lines[i] if i < len(lines) else ""
    frames += 1
    for ev in line.split():
        if ev == "NONE":
            continue
        events += 1
        if ev == "QUIT" or ev == "ESC":
            running = False
    if not running:
        break
print("So khung hinh da chay:", frames)
print("So su kien da xu ly:", events)
print("Game da dong" if not running else "Game van dang chay")
