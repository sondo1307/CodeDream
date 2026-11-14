import random, sys
# Sinh test: a, b moi so tren mot dong (1..10000), kem mot dong thu ba thua (nhu test OJ, bi bo qua)
i = int(sys.argv[1]); random.seed(i)
HI = [10000, 10000]
if i == 0: v = [1]*2
elif i == 1: v = HI[:]
elif i == 2: v = [1] + HI[1:]
elif i == 3: v = HI[:1] + [1]
elif i == 4: v = [777, 777]
elif i < 9: v = [random.randint(1, 10) for _ in HI]
else: v = [random.randint(1, h) for h in HI]
extra = random.choice([v[0], random.randint(1, 10000)])
for x in v: print(x)
print(extra)
