import sys, random, json
random.seed(344)
T = []
def arr(a): return " ".join(map(str,a))
import string
al=string.ascii_letters+string.digits+"_"
def word(L): return "".join(random.choice(al) for _ in range(L))
def make(n,m,maxcode,hitp,L=10):
    codes=random.sample(range(maxcode+1),n)
    s="%d %d\n"%(n,m)+"".join("%d %s\n"%(c,word(random.randint(1,L))) for c in codes)
    for _ in range(m):
        s+="%d\n"%(random.choice(codes) if random.random()<hitp else random.randint(0,maxcode))
    return s
T.append("1 1\n0 int\n0\n"); T.append("1 1\n1000 int\n0\n"); T.append("1 3\n5 for\n5\n5\n6\n")
for n,m,mc,h,L in [(5,5,10,0.5,8),(10,20,1000,0.8,10),(100,100,1000,0.9,20),(100,100,1000,0.0,5),(100,100,150,1.0,255),(50,100,1000,0.5,255),(3,100,3,1.0,6),(100,1,100,1.0,10),(20,50,1000,0.3,12),(70,90,500,0.7,30),(100,100,99,0.5,1),(40,40,1000,1.0,100)]:
    T.append(make(n,m,mc,h,L))
print(json.dumps(T))
