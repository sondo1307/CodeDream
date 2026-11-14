import random, sys
i = int(sys.argv[1])
c = [10, 99, 11, 90, 19, 50, 55, 23, 81]
rest = [x for x in range(10, 100) if x not in c]
random.Random(2024).shuffle(rest)
n = c[i] if i < len(c) else rest[i - len(c)]
print(n)
