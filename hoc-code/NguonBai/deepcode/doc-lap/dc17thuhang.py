import sys
d = sys.stdin.read().split()
n = int(d[0])
a = list(map(int, d[1:1 + n]))
s = int(d[1 + n])
r = 1 + sum(1 for v in a if v > s)
print(f"Hang: {r}")
print("Vao TOP 5!" if r <= 5 else "Chua vao TOP 5")
