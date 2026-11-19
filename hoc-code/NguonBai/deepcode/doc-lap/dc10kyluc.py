n = int(input())
ghi = []
for _ in range(n):
    ten, diem = input().strip().rsplit(",", 1)
    ghi.append((ten.strip(), int(diem)))
with open("luot_choi.txt", "w", encoding="utf-8") as f:
    for ten, diem in ghi:
        f.write(f"{ten},{diem}\n")
kl = {}
sl = {}
with open("luot_choi.txt", "r", encoding="utf-8") as f:
    for d in f:
        d = d.strip()
        if not d:
            continue
        ten, diem = d.rsplit(",", 1)
        diem = int(diem)
        if ten not in kl or diem > kl[ten]:
            kl[ten] = diem
        sl[ten] = sl.get(ten, 0) + 1
for ten in sorted(kl):
    print(f"{ten}: ky luc {kl[ten]}, {sl[ten]} luot")
