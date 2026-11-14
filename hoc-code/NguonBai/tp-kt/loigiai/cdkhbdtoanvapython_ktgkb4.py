import sys
n = int(sys.stdin.read().split()[0])
s = 0
kq = []
for i in range(1, n + 1):
    s = s + i
    kq.append(str(s))
print(" ".join(kq))
