import random,json,string
random.seed(262)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("Hi Hi\n")
T.append("a\n")
T.append("ABC\n")
T.append("abc def\n")
T.append("Code Dream 2024!\n")
for k in range(8): T.append(" ".join(words(random.randint(1,20),1,10,string.ascii_letters+D))+"\n")
T.append(rs(100000,string.ascii_letters)+"\n")
T.append(rs(100000,U)+"\n")
print(json.dumps(T))
