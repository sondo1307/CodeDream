import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(293)
def enc(s): return "".join(str(ord(c)) for c in s)
for s in ["a","z","abc","codedream","dcba","abcdefghijklmnopqrstuvwxyz"]: T.append(enc(s)+"\n")
T.append(enc(rs(33333,L))+"\n"); T.append(enc(rs(50000,"abc"))+"\n"); T.append(enc(rs(33333,"xyz"))+"\n")
while len(T)<15: T.append(enc(rs(random.randint(1,30),L))+"\n")
print(json.dumps(T))
