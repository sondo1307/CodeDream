import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(286)
for s in ["a","ab","abc","aaa","code"]: T.append(s+"\n")
T.append(rs(120,L+U+D)+"\n"); T.append(rs(100,L)+"\n")
while len(T)<15: T.append(rs(random.randint(1,30),L+D)+"\n")
print(json.dumps(T))
