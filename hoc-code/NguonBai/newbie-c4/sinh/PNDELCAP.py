import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(278)
for s in ["a","Ab","aB","codedream","XyZw","aBCDEFGh"]: T.append(s+"\n")
T.append(rs(100000,L+U)+"\n"); T.append(rs(100000,L)+"\n")
for _ in range(7): T.append("".join(rs(random.randint(1,4),L)+rs(random.randint(0,2),U) for _ in range(random.randint(1,15)))+"\n")
print(json.dumps(T))
