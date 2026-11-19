n = int(input())
with open("scores.txt", "w", encoding="utf-8") as f:
    for i in range(n):
        f.write(input().strip() + "\n")
total = 0
count = 0
best_name = ""
best_score = -1
with open("scores.txt", "r", encoding="utf-8") as f:
    for line in f:
        name, score = line.strip().split(",")
        score = int(score)
        total += score
        count += 1
        if score > best_score:
            best_name = name
            best_score = score
print("Trung binh:", round(total / count, 2))
print("Cao nhat:", best_name, best_score)
