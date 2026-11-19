import sys
a = list(map(int, sys.stdin.read().split()))
n = a[0]
q = []
p = 1
for i in range(n):
    q.append(a[p:p + 4])
    p += 4
m = a[p]; p += 1
song = [True] * n
diem = 0
for c in a[p:p + m]:
    best = -1
    for i in range(n):
        if not song[i]:
            continue
        x, y, w, h = q[i]
        if x <= c < x + w:
            if best == -1 or y + h > q[best][1] + q[best][3]:
                best = i
    if best == -1:
        print("Truot")
    else:
        song[best] = False
        diem += 10
        print("Trung quai " + str(best + 1))
print("Diem: " + str(diem))
