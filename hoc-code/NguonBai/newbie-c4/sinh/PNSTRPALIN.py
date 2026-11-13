import random,json,string
random.seed(273)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

def pal(n,a=L):
    h=rs(n//2,a); return h+(rs(1,a) if n%2 else "")+h[::-1]
T.append("hah\n")
T.append("abc\n")
T.append("a\n")
T.append("aa\n")
T.append("ab\n")
T.append("abba\n")
for k in range(7):
    s=pal(random.randint(1,50),random.choice([L,"ab",string.ascii_letters]))
    if k%2 and len(s)>1:
        s=list(s); p=random.randrange(len(s)//2); s[p]="z" if s[len(s)-1-p]!="z" else "y"; s="".join(s)
    T.append(s+"\n")
T.append(pal(1000)+"\n")
s=pal(1000); T.append(s[:499]+("a" if s[499]!="a" else "b")+s[500:]+"\n")
print(json.dumps(T))
