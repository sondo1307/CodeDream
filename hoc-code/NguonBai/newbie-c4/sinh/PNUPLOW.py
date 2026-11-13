import random,json,string
random.seed(263)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("CodeDream\n3 6\n")
T.append("a\n1 1\n")
T.append("AbC\n1 3\n")
T.append("Hello World\n1 11\n")
T.append("abc123XYZ\n3 8\n")
for k in range(8):
    n=random.randint(1,60); s=rs(n,string.ascii_letters+D); i=random.randint(1,n); j=random.randint(i,n); T.append(s+"\n%d %d\n"%(i,j))
T.append(rs(100000,string.ascii_letters)+"\n1 100000\n")
T.append(rs(100000,string.ascii_letters)+"\n50000 50001\n")
print(json.dumps(T))
