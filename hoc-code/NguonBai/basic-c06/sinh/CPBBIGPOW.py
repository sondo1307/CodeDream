import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
fixed = [(1,1),(200,200),(1,200),(200,1),(3,2),(10,1)]
if k < len(fixed): n, m = fixed[k]
else: n, m = random.randint(1,200), random.randint(1,200)
print(n, m)
