import random, sys
sys.set_int_max_str_digits(0)
random.seed(int(sys.argv[1]) * 7919 + 13)
k = int(sys.argv[1])
def smooth(maxd):
    x = 1
    while True:
        y = x * random.choice([2, 3, 5, 7])
        if len(str(y)) > maxd: return x
        x = y
if k == 0: a = list(range(0, 10))
elif k == 1: a = list(range(10, 101))
elif k == 2: a = [11, 13, 97, 10, 100, 1000, 362880, 1024, 5040]
elif k < 8:
    a = []
    for _ in range(random.randint(5, 30)):
        if random.random() < 0.6: a.append(smooth(random.randint(2, 40)))
        else: a.append(random.randint(10, 10**random.randint(2, 30)))
elif k < 12:
    a = [smooth(random.randint(500, 1000)) for _ in range(5)] + [random.randint(10**998, 10**1000 - 1)]
    a = [x for x in a if len(str(x)) <= 1000]
else:
    a = []
    for _ in range(100):
        x = smooth(random.randint(900, 1000))
        if random.random() < 0.2: x = x * 11
        if len(str(x)) <= 1000: a.append(x)
print('\n'.join(map(str, a)))
