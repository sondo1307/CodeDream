import random,json
random.seed(238);T=[]
ln=[1,1]
for i in range(2,46): ln.append(ln[-1]+ln[-2])
def t(q): T.append('%d\n'%len(q)+''.join('%d %d\n'%x for x in q))
t([(0,1),(1,1),(3,2),(7,7)]);t([(0,1)]);t([(45,ln[45])]);t([(45,1),(45,2),(44,ln[44]),(2,1),(2,2)])
t([(n,ln[n]) for n in range(46)]);t([(n,1) for n in range(46)])
for _ in range(7):
    q=[]
    for _ in range(random.randint(1,100)):
        n=random.randint(0,45);q.append((n,random.randint(1,ln[n])))
    t(q)
t([(random.randint(40,45),0)[0:1]+(0,) for _ in range(0)] or [(45,random.randint(1,ln[45])) for _ in range(100)])
t([(n,random.randint(1,ln[n])) for n in [random.randint(0,10) for _ in range(100)]])
print(json.dumps(T))
