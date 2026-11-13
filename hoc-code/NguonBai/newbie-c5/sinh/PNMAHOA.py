import sys, random, json
random.seed(345)
T = []
def arr(a): return " ".join(map(str,a))
import itertools
al="abcdefghijklmnopqrstuvwxyz"
def valid(): L=random.randint(1,5); return "".join(sorted(random.sample(al,L)))
def anyw(): return "".join(random.choice(al) for _ in range(random.randint(1,5)))
T.append("1\na\n"); T.append("1\nvwxyz\n"); T.append("1\naa\n"); T.append("5\nab\naz\nbc\nyz\nabcde\n")
T.append("6\nzyx\nba\naab\nabcdd\nzz\nedcba\n")
T.append("6\nabcdz\nwxyz\nuvwxy\nz\ny\nxyz\n")
for n,p in [(10,0.5),(50,0.9),(200,0.3),(1000,0.7),(5000,0.5),(20000,0.8),(40000,0.5)]:
    T.append("%d\n%s\n"%(n,"\n".join(valid() if random.random()<p else anyw() for _ in range(n))))
T.append("26\n%s\n"%"\n".join(al))
T.append("40000\n%s\n"%"\n".join(valid() for _ in range(40000)))
print(json.dumps(T))
