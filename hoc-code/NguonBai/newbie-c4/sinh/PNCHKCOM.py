import random,json,string
random.seed(271)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

def gen(n1,n2,q,a=L):
    s1=rs(n1,a); s2=rs(n2,a); m=min(n1,n2)
    return "%s %s\n%d\n"%(s1,s2,q)+"".join("%d\n"%random.randint(1,m) for _ in range(q))
T.append("hihi hello\n2\n1\n4\n")
T.append("a a\n1\n1\n")
T.append("a b\n1\n1\n")
T.append("abc abd\n3\n1\n2\n3\n")
for k in range(9): T.append(gen(random.randint(1,30),random.randint(1,30),random.randint(1,20),random.choice([L,"ab","abc"])))
T.append(gen(60000,60000,25000,"ab"))
T.append(gen(100000,1000,30000,"abc"))
print(json.dumps(T))
