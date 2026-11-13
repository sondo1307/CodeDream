import sys, random, json
random.seed(176)
def mk(x,y,a): return '%d %d %d\n%s\n'%(len(a),x,y,' '.join(map(str,a)))
T=[mk(1,1,[1,2]),mk(100,100,[1,100,101,199,200]),mk(2,1,[2,3,4,5,1]),mk(3,2,[2,3,5,7,9,11]),mk(1,2,[2,3,5,7]),mk(100,1,[97,101,103,1000000,999983]),
   mk(5,6,[5,11,17,23,29,35,41,47]),mk(1,100,[101,401,601,701,1201,1301])]
T.append(mk(1,1,[random.randint(1,10**6) for _ in range(40000)]))
T.append(mk(7,6,[random.randint(1,10**6) for _ in range(40000)]))
T.append(mk(13,30,[random.choice([999983,999979,13,43,73,103,random.randint(1,10**6)]) for _ in range(40000)]))
while len(T)<15:
    n=random.randint(2,100); T.append(mk(random.randint(1,100),random.randint(1,100),[random.randint(1,random.choice([200,10**6])) for _ in range(n)]))
print(json.dumps(T))
