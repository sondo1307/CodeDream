import random,json,string
random.seed(272)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

def good(n): return "".join(random.choice(L) if p%2==0 else random.choice(U) for p in range(n))
T.append("CodeDream\n")
T.append("cOdEdReAm\n")
T.append("a\n")
T.append("A\n")
T.append("aB\n")
T.append("Ab\n")
for k in range(7):
    s=good(random.randint(1,40))
    if k%2:
        s=list(s); p=random.randrange(len(s)); s[p]=s[p].swapcase(); s="".join(s)
    T.append(s+"\n")
T.append(good(1000)+"\n")
s=good(1000); T.append(s[:-1]+s[-1].lower()+"\n")
print(json.dumps(T))
