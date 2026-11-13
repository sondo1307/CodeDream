import random,json,string
random.seed(255)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("Where your dreams come true\n")
T.append("a\n")
T.append("   hello   \n")
T.append("one two\n")
for k in range(9): T.append(spaced(words(random.randint(1,30)),4)+"\n")
ws=words(150,1,4); T.append(spaced(ws,1,False)[:1000].rstrip()+"\n")
T.append(spaced(["x"]*200,3)[:1000].rstrip()+"\n")
print(json.dumps(T))
