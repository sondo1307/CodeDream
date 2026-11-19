n = int(input())
diem = {}
for _ in range(n):
    p = input().split()
    diem[p[0]] = int(p[1])
q = int(input())
out = []
for _ in range(q):
    ten = input().strip()
    try:
        out.append(ten + ": " + str(diem[ten]))
    except KeyError:
        out.append(ten + ": khong tim thay")
print("\n".join(out))
