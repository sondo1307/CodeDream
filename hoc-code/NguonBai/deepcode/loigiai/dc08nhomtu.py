n = int(input())
words = input().split()
groups = {}
for w in words:
    first = w[0]
    if first not in groups:
        groups[first] = []
    if w not in groups[first]:
        groups[first].append(w)
for letter in sorted(groups):
    line = letter + ":"
    for w in sorted(groups[letter]):
        line = line + " " + w
    print(line)
