import random,json,string
random.seed(264)
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,a=L): return "".join(random.choice(a) for _ in range(n))
def words(k,lo=1,hi=8,a=string.ascii_letters): return [rs(random.randint(lo,hi),a) for _ in range(k)]
def spaced(ws,maxgap=3,edge=True):
    s=" "*random.randint(0,maxgap) if edge else ""
    s+=(" ".join([""]*0)).join(w+" "*random.randint(1,maxgap) for w in ws[:-1])+ws[-1]
    if edge: s+=" "*random.randint(0,maxgap)
    return s
T=[]

T.append("8\ncodee\ndream\n")
T.append("0\nabc\nabc\n")
T.append("0\nabc\nabd\n")
T.append("25\nabc\nabcd\n")
T.append("25\naz\nza\n")
T.append("24\naz\nza\n")
T.append("1\na\nb\n")
for k in range(6):
    n=random.randint(1,30); x=rs(n); kk=random.randint(0,25)
    y="".join(chr(max(97,min(122,ord(c)+random.randint(-kk,kk)))) for c in x)
    if k%2: y=list(y); p=random.randrange(n); y[p]="a" if x[p]>"m" else "z"; y="".join(y)
    T.append("%d\n%s\n%s\n"%(kk,x,y))
x=rs(10000); y="".join(chr(max(97,min(122,ord(c)+random.randint(-3,3)))) for c in x); T.append("3\n%s\n%s\n"%(x,y))
x=rs(10000); y=x[:-1]+("a" if x[-1]=="z" else "z"); T.append("5\n%s\n%s\n"%(x,y))
print(json.dumps(T))
