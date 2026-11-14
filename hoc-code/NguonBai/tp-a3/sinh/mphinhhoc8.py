import random, sys
i = int(sys.argv[1]); random.seed(2000 + i)
FIX = [['1','1'],['10000','10000'],['1','0.1'],['10000','0.01'],['9','10'],['25','20']]
if i < len(FIX): v = FIX[i]
else: v = [str(random.randint(1, 10000 if i % 2 else 200)), random.choice(['%d' % random.randint(1, 100), '%.1f' % random.uniform(0.1, 100), '%.2f' % random.uniform(0.01, 10000)])]
for x in v: print(x)
