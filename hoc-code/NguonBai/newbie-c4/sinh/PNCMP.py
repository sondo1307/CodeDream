import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(275)
def num(n): return random.choice("123456789")+rs(n-1,D)
P=[("1","1"),("1","2"),("9","10"),("100","99"),("12345","12346")]
a=num(100000); P.append((a,a)); b=a[:-1]+str((int(a[-1])+1)%10); P.append((a,b))
P.append((num(100000),num(99999))); P.append((num(5),num(100000)))
a=num(1000); P.append((a,a[:500]+("0" if a[500]!="0" else "1")+a[501:]))
for _ in range(5): n=random.randint(1,30); P.append((num(n),num(n)))
for a,b in P: T.append(a+"\n"+b+"\n")
print(json.dumps(T))
