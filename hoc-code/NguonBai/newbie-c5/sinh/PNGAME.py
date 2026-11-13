import sys, random, json
random.seed(346)
T = []
def arr(a): return " ".join(map(str,a))
def make(n,A,B): return "%d\n%d %s\n%d %s\n"%(n,len(A),arr(A),len(B),arr(B))
T.append(make(1,[1],[1])); T.append(make(2,[1],[1])); T.append(make(2,[1],[2])); T.append(make(5,[1,2,3,4,5],[3]))
T.append(make(5,[5,4],[3,2,1])); T.append(make(5,[5,4],[3,2,4]))
def rnd(n,miss):
    lv=list(range(1,n+1)); random.shuffle(lv)
    if miss: lv=lv[:-miss]
    k=random.randint(0,len(lv)); A=lv[:k] or [lv[0]]; B=lv[k:] or [lv[-1]]
    A=A+random.sample(B,min(len(B),random.randint(0,3))); random.shuffle(A); random.shuffle(B)
    return make(n,A,B)
for n,miss in [(10,0),(10,1),(100,0),(1000,3),(5000,0),(20000,0),(20000,1),(30000,0)]: T.append(rnd(n,miss))
T.append(make(30000,list(range(1,30001)),[30000]))
print(json.dumps(T))
