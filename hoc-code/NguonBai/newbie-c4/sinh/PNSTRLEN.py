import random,json,string
random.seed(258)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("code dream\n")
T.append("a\n")
T.append("ab cd\n")
for k in range(9): T.append(" ".join(words(random.randint(1,30),1,10))+"\n")
T.append(" ".join(words(200,1,4))[:1000].rstrip()+"\n")
T.append("x"*1000+"\n")
T.append("Where your dreams come true\n")
print(json.dumps(T))
