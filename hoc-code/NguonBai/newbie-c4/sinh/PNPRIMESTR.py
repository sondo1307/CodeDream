import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(291)
for s in ["a","ab","Aa","abc","Code Dream","Where your dreams come true","abcdefghijklmnopqrstuvwxyz","aA bB cC","abcdefghijk"]: T.append(s+"\n")
T.append(" ".join(rs(random.randint(1,10),L+U) for _ in range(180))[:1000].strip()+"\n")
while len(T)<15: T.append(" ".join(rs(random.randint(1,8),L+U) for _ in range(random.randint(1,6)))+"\n")
print(json.dumps(T))
