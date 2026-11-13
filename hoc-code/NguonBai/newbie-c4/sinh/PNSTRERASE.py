import random,json,string
random.seed(260)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("codethedream\n5 7\n")
T.append("abc\n1 3\n")
T.append("abc\n2 2\n")
T.append("abcdef\n1 1\n")
T.append("abcdef\n6 6\n")
for k in range(8):
    n=random.randint(2,50); i=random.randint(1,n); j=random.randint(i,n); T.append(rs(n,string.ascii_letters+D)+"\n%d %d\n"%(i,j))
T.append(rs(1000)+"\n2 999\n")
T.append(rs(1000)+"\n500 500\n")
print(json.dumps(T))
