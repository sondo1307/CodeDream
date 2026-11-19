words = input().lower().split()
count = {}
for w in words:
    count[w] = count.get(w, 0) + 1
best = ""
best_count = 0
for w, c in count.items():
    if c > best_count:
        best_count = c
        best = w
print(len(count))
print(best, best_count)
