n = int(input())
best_name = ""
best_total = -1
for i in range(n):
    parts = input().split()
    name = parts[0]
    scores = []
    for p in parts[1:]:
        scores.append(int(p))
    if min(scores) >= 3 and sum(scores) > best_total:
        best_total = sum(scores)
        best_name = name
if best_name == "":
    print("Khong co y tuong phu hop")
else:
    print(f"Chon: {best_name} ({best_total} diem)")
