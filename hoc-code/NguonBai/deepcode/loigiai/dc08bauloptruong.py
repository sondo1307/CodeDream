n = int(input())
votes = {}
for i in range(n):
    name = input()
    votes[name] = votes.get(name, 0) + 1
best = ""
best_count = 0
for name in sorted(votes):
    if votes[name] > best_count:
        best_count = votes[name]
        best = name
print(best, best_count)
