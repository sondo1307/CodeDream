import random,json,string
random.seed(269)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

def gen(n,q,a=L):
    s=rs(n,a); r=s+"\n%d\n"%q
    for _ in range(q): r+="%d %d\n"%(random.randint(1,n),random.randint(1,n))
    return r
T.append("ocreddeam\n2\n1 2\n3 6\n")
T.append("a\n1\n1 1\n")
T.append("ab\n1\n1 2\n")
T.append("ab\n2\n1 2\n2 1\n")
T.append("abcde\n1\n3 3\n")
for k in range(8): T.append(gen(random.randint(1,30),random.randint(1,20),string.ascii_letters+D))
T.append(gen(1000,1000))
T.append(gen(1000,1000,"ab"))
print(json.dumps(T))
