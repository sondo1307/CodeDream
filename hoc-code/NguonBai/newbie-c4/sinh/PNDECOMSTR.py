import random,json,string
random.seed(265)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

def enc(runs):
    return "".join((str(c) if c>1 else "")+ch for ch,c in runs)
def rr(k,maxc=9):
    runs=[];prev=""
    for _ in range(k):
        ch=random.choice([c for c in L if c!=prev]); prev=ch; runs.append((ch,random.randint(1,maxc)))
    return runs
T.append("2co3d4e\n")
T.append("a\n")
T.append("9z\n")
T.append("abc\n")
T.append("4a3b\n")
T.append("3ab\n")
for k in range(7): T.append(enc(rr(random.randint(1,30)))+"\n")
T.append(enc(rr(60000))+"\n")
T.append(enc(rr(30000,9)).replace("","")[:0]+"".join("9"+("a" if i%2 else "b") for i in range(100000))+"\n")
print(json.dumps(T))
