m, k = [int(x) for x in input().split()]
names = []
guesses = []
for i in range(m):
    parts = input().split()
    p = [int(x) for x in parts[1:]]
    ch = [p[j] - p[j - 1] for j in range(1, k)]
    guess = p[-1] + sum(ch) / len(ch)
    names.append(parts[0])
    guesses.append(guess)
    print(f"{parts[0]}: du doan {guess:.1f}")
best = guesses.index(max(guesses))
print("Du doan dan dau:", names[best])
