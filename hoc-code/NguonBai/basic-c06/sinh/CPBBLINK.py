import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
if k == 0: a = [1, 1]
elif k == 1: a = [10**6, 10**6]
elif k == 2: a = [5] * 30
elif k == 3: a = [999983, 999979]
elif k == 4: a = list(range(1, 31))
elif k == 5: a = [10**6 - i for i in range(30)]
elif k == 6: a = [999983, 999979, 999961, 999959, 999953, 999931, 999917, 999907, 999883, 999863] * 3
else: a = [random.randint(1, 10**6 if k > 9 else 50) for _ in range(random.randint(2, 30))]
print(len(a)); print(*a)
