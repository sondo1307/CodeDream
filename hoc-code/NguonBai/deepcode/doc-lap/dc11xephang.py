names = input().split()
q = int(input())
out = []
for _ in range(q):
    try:
        s = input()
    except EOFError:
        s = ""
    try:
        h = int(s)
    except ValueError:
        out.append("Hang phai la so")
        continue
    if 1 <= h <= len(names):
        out.append(names[h - 1])
    else:
        out.append("Khong co hang nay")
print("\n".join(out))
