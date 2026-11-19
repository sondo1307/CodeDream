n = int(input())
data = []
for i in range(n):
    name, score = input().split()
    data.append((name, int(score)))
ranked = sorted(data, key=lambda p: (-p[1], p[0]))
for pos, (name, score) in enumerate(ranked, start=1):
    print(f"{pos}. {name} {score}")
