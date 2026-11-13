import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
fixed = [(3,1),(4,2),(10**100,10**100-2),(10**100,2)]
if k < len(fixed):
    t, h = fixed[k]
else:
    d = random.choice([1,5,20,60,100]) if k < 13 else 100
    while True:
        b = random.randint(1, 10**d // 2)
        a = b + random.randint(1, 10**d // 2)
        if a + b <= 10**100: break
    t, h = a + b, a - b
print(t); print(h)
