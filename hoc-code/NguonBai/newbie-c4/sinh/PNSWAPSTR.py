import random,json,string
random.seed(270)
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
    for _ in range(q):
        i=random.randint(1,n); j=random.randint(i,n); r+="%d %d\n"%(i,j)
    return r
T.append("ocreddeam\n2\n3 6\n5 8\n")
T.append("a\n1\n1 1\n")
T.append("abc\n1\n1 3\n")
T.append("abc\n1\n3 3\n")
T.append("abcdef\n2\n2 4\n6 6\n")
for k in range(8): T.append(gen(random.randint(1,30),random.randint(1,20),string.ascii_letters+D))
T.append(gen(1000,100))
T.append(gen(1000,100,"abc"))
print(json.dumps(T))
