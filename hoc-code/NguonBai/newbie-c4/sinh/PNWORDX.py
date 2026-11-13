import random,json,string
random.seed(257)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("4\ncodedream   is the   best\n")
T.append("1\nhello\n")
T.append("1\n   first   second  \n")
T.append("2\n   first   second  \n")
for k in range(10):
    ws=words(random.randint(1,25)); s=spaced(ws,3)[:255]
    n=len(s.split()); T.append(str(random.randint(1,n))+"\n"+s+"\n")
s=" ".join(["ab"]*85); T.append(str(len(s.split()))+"\n"+s+"\n")
print(json.dumps(T))
