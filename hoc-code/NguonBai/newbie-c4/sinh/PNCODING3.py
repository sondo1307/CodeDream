import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(283)
def sen(n):
    w=[]
    while len(" ".join(w))<n: w.append(rs(random.randint(1,8),L))
    return " ".join(w)[:n].strip()
for s in ["a","z","abcdefghijklmnopqrstuvwxyz","xlwv wivzn","frgh guhdp","a b c"]: T.append(s+"\n")
T.append(rs(1000,L)+"\n"); T.append(sen(1000)+"\n")
while len(T)<15: T.append(sen(random.randint(1,200))+"\n")
print(json.dumps(T))
