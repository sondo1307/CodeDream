import random,json
random.seed(112)
def mk(a,b,c):return '%d %d %d\n%s\n%s\n%s\n'%(len(a),len(b),len(c),' '.join(map(str,a)),' '.join(map(str,b)),' '.join(map(str,c)))
def r(n,m=100):return [random.randint(1,m) for _ in range(n)]
T=[mk([1],[1],[1]),mk([1],[2],[3]),mk([100],[50,50],[25]*4),mk([3,3],[2,2,2],[1]*6),mk([100]*3,[100]*3,[100]*3),mk([2],[1],[1])]
T.append(mk(r(30000,3),r(30000,3),r(30000,3)))
T.append(mk(r(25000),r(25000),r(25000)))
T.append(mk([1]*40000,[2]*20000,[4]*10000))
while len(T)<15:
    m=random.choice([2,5,100]);T.append(mk(r(random.randint(1,30),m),r(random.randint(1,30),m),r(random.randint(1,30),m)))
print(json.dumps(T))
