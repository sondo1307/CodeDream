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
ds.sort(key=lambda x: (-x[1], x[0]))
with open("top3.txt", "w", encoding="utf-8") as f:
    for i, (ten, diem) in enumerate(ds[:3], 1):
        f.write(f"{i}. {ten} - {diem}\n")
with open("top3.txt", "r", encoding="utf-8") as f:
    for d in f:
        print(d.rstrip("\n"))
