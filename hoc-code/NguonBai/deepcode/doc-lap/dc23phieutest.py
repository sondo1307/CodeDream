n = int(input())
loi = []
for _ in range(n):
    parts = input().split(";")
    ten = parts[0].strip()
    md = parts[1].strip() if len(parts) > 1 else ""
    tt = parts[2].strip() if len(parts) > 2 else ""
    if md == tt:
        print(ten + ": DAT")
    else:
        print(ten + ": LOI")
        loi.append(ten)
if loi:
    print("Can sua: " + ", ".join(loi))
else:
    print("San sang push!")
