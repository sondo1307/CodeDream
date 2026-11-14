import random, sys
i = int(sys.argv[1]); random.seed(i)
# OJ: Green = (a - 2k + b) // 2, Pink = Green - b; a - 2k + b co the le.
# Chon k, p (Pink >= 1), b, va le (0/1): a = 2p + b + 2k + le <= 100
fixed = [(1,1,1,0),(1,1,96,0),(48,1,1,0),(1,48,1,0),(10,30,20,0),(3,10,1,0),
         (1,1,1,1),(2,1,1,1),(17,14,28,1),(25,1,36,1)]  # (k, p, b, le)
if i < len(fixed): k,p,b,le = fixed[i]
else:
    while True:
        k = random.randint(1,48); p = random.randint(1,48); b = random.randint(1,97); le = random.randint(0,1)
        if 2*p + b + 2*k + le <= 100: break
a = 2*p + b + 2*k + le
assert 1 <= a <= 100
print(k); print(a); print(b)
