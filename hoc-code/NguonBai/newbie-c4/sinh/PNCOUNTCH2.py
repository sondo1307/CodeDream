import random,json,string
random.seed(267)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

P=string.ascii_letters+D+"!@#$%^&*()_+-=.,"
T.append("Ngay02tHAng09naM1945@\n")
T.append("a\n")
T.append("A\n")
T.append("7\n")
T.append("@#$%\n")
T.append("ABCdef123\n")
for k in range(7): T.append(rs(random.randint(1,80),P)+"\n")
T.append(rs(100000,P)+"\n")
T.append(rs(100000,D)+"\n")
print(json.dumps(T))
