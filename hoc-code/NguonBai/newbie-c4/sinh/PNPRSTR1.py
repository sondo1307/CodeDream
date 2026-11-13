import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(285)
for s in ["a","ab","abcd","codedream","aaaa"]: T.append(s+"\n")
T.append(rs(255,L+U+D)+"\n"); T.append(rs(254,L)+"\n")
while len(T)<15: T.append(rs(random.randint(1,50),L+U+D)+"\n")
print(json.dumps(T))
