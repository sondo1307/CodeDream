import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(276)
for k,s in [(1,"abc"),(2,"a"),(100000,"abc"),(3,"abcdefghi"),(1,"z")]: T.append("%d\n%s\n"%(k,s))
T.append("%d\n%s\n"%(2,rs(100000,L+U+D)))
T.append("%d\n%s\n"%(100000,rs(100000,L)))
T.append("%d\n%s\n"%(99999,rs(100000,L)))
for _ in range(7): T.append("%d\n%s\n"%(random.randint(1,12),rs(random.randint(1,60),L+U+D)))
print(json.dumps(T))
