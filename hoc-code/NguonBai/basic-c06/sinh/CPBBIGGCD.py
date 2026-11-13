import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
if k == 0: a = [7]
elif k == 1: a = [10**9, 10**9]
elif k == 2: a = [1]*5
elif k == 3: a = [6]*100
elif k == 4: a = [12, 18]
elif k == 5: a = [10**9 - random.randint(0,1000) for _ in range(100)]
elif k == 6: a = [999999937, 999999929, 999999893]
elif k < 10:
    g = random.randint(1, 1000); a = [g * random.randint(1, 10**6 // 1) for _ in range(random.randint(2,100))]
    a = [x for x in a if x <= 10**9] or [g]
else:
    a = [random.randint(1, 10**9 if k > 12 else 100) for _ in range(random.randint(2, 100))]
print(len(a)); print(*a)
