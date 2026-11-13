import random,json
random.seed(113)
B=10**9
def mk(k,a):return '%d %d\n%s\n'%(len(a),k,' '.join(map(str,a)))
T=[mk(1,[1,1]),mk(1,[B,B]),mk(2,[1,2,3,4]),mk(1,[5,1,1,1,5]),mk(3,[1]*6),mk(2,[9,9,9,1,1,1,1]),mk(1,[3,9,8,1]),mk(1,[10,1,1,1,1,1,1,1,1,1,1])]
T.append(mk(1000,[random.randint(1,B) for _ in range(28000)]))
T.append(mk(14000,[random.randint(1,B) for _ in range(28000)]))
T.append(mk(7,[random.randint(1,B) for _ in range(28000)]))
while len(T)<15:
    n=random.randint(2,50);T.append(mk(random.randint(1,n//2),[random.randint(1,random.choice([10,B])) for _ in range(n)]))
print(json.dumps(T))
