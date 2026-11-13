import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
fixed = [1, 2, 3, 20, 101, 10**100, 10**100 - 1]
if k < len(fixed): m = fixed[k]
else:
    d = random.choice([3, 6, 18, 50, 100])
    n = random.randint(1, 10**d - 1)
    if k % 3 == 0: m = random.randint(1, 10**d)
    else: m = n + sum(map(int, str(n)))
    m = min(m, 10**100)
print(m)
