import sys, random, json
random.seed(171)
def mk(a): return '%d\n%s\n'%(len(a),' '.join(map(str,a)))
big_primes=[999999937,999999929,1000000007-8,998244353,999999893]
T=[mk([2]),mk([4]),mk([6]),mk([2,3,4,5,6,7,8,9,10,11,12]),mk([9,25,49,8,16,4,4]),mk([999999937,998244353,1000000000,999999999]),
   mk([961,1369,1849,2809,3481]),mk([999963*0+31607*31607, 46337*2, 65537,65536])]
T.append(mk([random.randint(2,10**9) for _ in range(30000)]))
T.append(mk([random.choice([999999937,998244353,999999893,999999929,2,3,4]) for _ in range(30000)]))
while len(T)<15:
    n=random.randint(5,200); T.append(mk([random.randint(2,random.choice([20,1000,10**9])) for _ in range(n)]))
print(json.dumps(T))
