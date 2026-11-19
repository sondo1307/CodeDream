n = int(input())
total = {}
for i in range(n):
    team, point = input().split()
    total[team] = total.get(team, 0) + int(point)
for team in sorted(total):
    print(f"{team}: {total[team]}")
leader = sorted(total, key=lambda t: (-total[t], t))[0]
print("Dan dau:", leader)
