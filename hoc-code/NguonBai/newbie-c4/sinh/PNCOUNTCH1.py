import random,json,string
random.seed(266)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("whereyourdreamscometrue\n")
T.append("a\n")
T.append("x\n")
T.append("abc\n")
T.append("aaabbbccc\n")
T.append("Hello123!@#\n")
for k in range(7): T.append(rs(random.randint(1,80),"abcdefABC123")+"\n")
T.append(rs(100000,"abcxyz")+"\n")
T.append("c"*100000+"\n")
print(json.dumps(T))
