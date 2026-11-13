import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(281)
def mk(sent): return "%d\n%s\n"%(len(sent)," ".join(str(27 if c==" " else ord(c)-96) for c in sent))
def sen(n):
    w=[]; 
    while len(" ".join(w))<n: w.append(rs(random.randint(1,8),L))
    return " ".join(w)[:n].strip()
for s in ["a","z","code dream","abcdefghijklmnopqrstuvwxyz","hello world"]: T.append(mk(s))
T.append(mk(rs(225,L)))
T.append(mk(sen(225)))
while len(T)<15: T.append(mk(sen(random.randint(1,224))))
print(json.dumps(T))
