import random,json,string
random.seed(259)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("codedreamcodedream true\n")
T.append("code x\n")
T.append("abcdef xyz\n")
T.append("cod e\n")
T.append("xxcode yy\n")
T.append("cocodecode AB\n")
for k in range(7):
    a=rs(random.randint(0,20),"codeqx"); T.append(a+rs(random.randint(0,3))+"code"*random.randint(0,2)+rs(random.randint(0,10),"code")+" "+rs(random.randint(1,10),string.ascii_letters)+"\n")
T.append(rs(500,"cdeo")+"code"+rs(496)+" "+rs(1000,string.ascii_letters)+"\n")
T.append(rs(1000,"abfgh")+" "+rs(1000)+"\n")
print(json.dumps(T))
