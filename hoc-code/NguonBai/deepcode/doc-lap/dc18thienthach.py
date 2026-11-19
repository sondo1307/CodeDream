import sys
a = list(map(int, sys.stdin.read().split()))
H, t, n = a[0], a[1], a[2]
roi = 0
for i in range(n):
    y, v = a[3 + 2 * i], a[4 + 2 * i]
    if y + v * t >= H:
        roi += 1
print("Con lai: " + str(n - roi))
print("Roi khoi: " + str(roi))
