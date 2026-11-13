import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(277)
for s in ["a","abc","1a","a1","codedream","x0123456789y"]: T.append(s+"\n")
T.append(rs(100000,L+D)+"\n"); T.append(rs(100000,L)+"\n")
for _ in range(7): T.append("".join(random.choice(L)+rs(random.randint(0,3),D) for _ in range(random.randint(1,30)))+"\n")
print(json.dumps(T))
