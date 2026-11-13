import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
f = [1, 2]
while f[-1] <= 10**100: f.append(f[-1] + f[-2])
fixed = [3, 4, 5, 89, 10**100, f[-2], f[-2] - 1, f[-3] + f[-5]]
if k < len(fixed): n = fixed[k]
else: n = random.randint(6, 10**random.choice([2, 5, 20, 60, 100]))
print(n)
