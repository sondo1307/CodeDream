n = int(input())
with open("scores.txt", "w", encoding="utf-8") as f:
    for i in range(n):
        f.write(input().strip() + "\n")
ranking = []
with open("scores.txt", "r", encoding="utf-8") as f:
    for line in f:
        name, score = line.strip().split(",")
        # Dùng -điểm để sort() tăng dần cho ra điểm giảm dần
        ranking.append([-int(score), name])
ranking.sort()
with open("top3.txt", "w", encoding="utf-8") as f:
    for i in range(min(3, len(ranking))):
        score = -ranking[i][0]
        name = ranking[i][1]
        f.write(f"{i + 1}. {name} - {score}\n")
with open("top3.txt", "r", encoding="utf-8") as f:
    print(f.read(), end="")
