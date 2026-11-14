import random, sys
# Sinh test: 3 so tu nhien, moi so tren mot dong, gioi han [10000, 10000, 10000]
i = int(sys.argv[1]); random.seed(i)
HI = [10000, 10000, 10000]
if i == 0: v = [1]*3
elif i == 1: v = HI[:]
elif i == 2: v = [1] + HI[1:]
elif i == 3: v = HI[:1] + [1]*2
elif i == 4: v = ([1]*(3-1) + HI[-1:]) if 3 > 2 else [777, 777]
elif i < 9: v = [random.randint(1, 10) for _ in HI]
else: v = [random.randint(1, h) for h in HI]
for x in v: print(x)
