n = int(input())
ghi = []
for _ in range(n):
    ten, diem = input().strip().rsplit(",", 1)
    ghi.append((ten.strip(), int(diem)))
with open("scores.txt", "w", encoding="utf-8") as f:
    for ten, diem in ghi:
        f.write(f"{ten},{diem}\n")
ds = []
with open("scores.txt", "r", encoding="utf-8") as f:
    for d in f:
        d = d.strip()
        if d:
            ten, diem = d.rsplit(",", 1)
            ds.append((ten, int(diem)))
tb = round(sum(x[1] for x in ds) / len(ds), 2)
best = ds[0]
for x in ds:
    if x[1] > best[1]:
        best = x
print(f"Trung binh: {tb}")
print(f"Cao nhat: {best[0]} {best[1]}")
