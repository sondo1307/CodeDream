import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
def one(big):
    if random.random() < 0.5:
        hi = 10**50 if big else 1000
        x = random.randint(1, hi) ** 2
    else:
        x = random.randint(1, 10**100 if big else 10**6)
        if random.random() < 0.3:
            s = random.randint(2, 10**50 if big else 1000); x = s*s + random.choice([-1, 1])
    return min(x, 10**100)
if k == 0: a = [2]
elif k == 1: a = [1]
elif k == 2: a = [10**100]
elif k == 3: a = [2, 3, 5, 7, 8, 10**100 - 1]
elif k == 4: a = [(10**50 - 1)**2, (10**50-1)**2 + 1, (10**50-1)**2 - 1]
else:
    big = k >= 9
    a = [one(big) for _ in range(random.randint(1, 1000) if k < 13 else 1000)]
print(len(a)); print(*a)
