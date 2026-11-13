import random,json,string
random.seed(254)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("An Thanh Nguyen\n")
T.append("A B C\n")
T.append("Nam Van Tran\n")
for k in range(10): T.append(" ".join(words(3,1,10))+"\n")
T.append(" ".join([rs(330,string.ascii_letters),rs(333,string.ascii_letters),rs(335,string.ascii_letters)])+"\n")
T.append("x yy zzz\n")
print(json.dumps(T))
