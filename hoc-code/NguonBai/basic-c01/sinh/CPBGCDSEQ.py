import random,json
random.seed(30)
def t(A,B): return '%d %d\n%s\n%s\n'%(len(A),len(B),' '.join(map(str,A)),' '.join(map(str,B)))
T=[t([1],[1]),t([10**7],[10**7]),t([9999991],[9999991]),t([9999991],[9999973]),t([1,1,1],[5,7]),t([2]*30,[4]*20),t([5,3,2,18],[6,7,10,3])]
T.append(t([2**23]*50,[3**14]*50))
P=[2,3,5,7,11,13]
for _ in range(4):
    n=random.randint(1,50);m=random.randint(1,50)
    def r():
        x=1
        while True:
            p=random.choice(P)
            if x*p>10**7 or random.random()<0.15: return x
            x*=p
    T.append(t([r() for _ in range(n)],[r() for _ in range(m)]))
T.append(t([random.randint(1,10**7) for _ in range(18000)],[random.randint(1,10**7) for _ in range(18000)]))
T.append(t([random.choice([2,3,5,7,9973,9999991,8388608,4782969,9765625]) for _ in range(18000)],[random.choice([2,3,5,7,9973,9999991,8388608,6561,390625]) for _ in range(18000)]))
T.append(t([random.randint(1,1000) for _ in range(35000)],[random.randint(1,1000) for _ in range(35000)]))
print(json.dumps(T))
