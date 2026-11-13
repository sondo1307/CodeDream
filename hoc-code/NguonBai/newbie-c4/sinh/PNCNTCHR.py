import random,json,string
random.seed(268)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

P=string.ascii_letters+D
T.append("Code Dream Where your dreams come true\n4\nC\nc\ne\nf\n")
T.append("a\n1\na\n")
T.append("a\n1\nb\n")
T.append("aaaa\n2\na\nA\n")
for k in range(9):
    s=" ".join(words(random.randint(1,20),1,8,P))[:1000]; m=random.randint(1,10)
    T.append(s+"\n%d\n"%m+"".join(random.choice(P)+"\n" for _ in range(m)))
s=rs(1000,"abcdeXYZ012"); T.append(s+"\n100\n"+"".join(random.choice("abcdeXYZ012fq")+"\n" for _ in range(100)))
s=" ".join(words(200,1,4,"ab"))[:1000].strip(); T.append(s+"\n3\na\nb\nc\n")
print(json.dumps(T))
