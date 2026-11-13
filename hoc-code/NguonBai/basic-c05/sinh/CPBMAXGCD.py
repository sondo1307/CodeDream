import random,json
random.seed(114)
B=10**9
def mk(a):return '%d\n%s\n'%(len(a),' '.join(map(str,a)))
T=[mk([1,1]),mk([7,13]),mk([B,B]),mk([B,1,B]),mk([2,3,5,7,11]),mk([6]*5),mk([12,18,24,7]),mk([999999937,999999937*0+999999937,5])]
g=123456;T.append(mk([g*random.randint(1,8000) for _ in range(30000)]+[999999999]))
T.append(mk([random.randint(1,B) for _ in range(30000)]))
g=7;a=[g*random.randint(1,B//g) for _ in range(30000)];a[15000]=1;T.append(mk(a))
while len(T)<15:
    g=random.randint(1,1000);n=random.randint(2,30);a=[g*random.randint(1,1000) for _ in range(n)]
    a[random.randrange(n)]=random.randint(1,B);T.append(mk(a))
print(json.dumps(T))
