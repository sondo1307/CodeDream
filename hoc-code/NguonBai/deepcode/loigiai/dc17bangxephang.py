def get_score(item):
    return item[1]
n = int(input())
results = []
for i in range(n):
    name, score = input().split()
    results.append([name, int(score)])
results = sorted(results)
ranking = sorted(results, key=get_score, reverse=True)
for i, item in enumerate(ranking[:5], start=1):
    print(f"{i}. {item[0]} - {item[1]}")
