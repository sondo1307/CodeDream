import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(289)
for s in ["a","aa","ab","ccodeeddoc","abcba","abba","abab","aab","abcabd"]: T.append(s+"\n")
x=rs(50000,L); y=list(x); random.shuffle(y); T.append(x+"".join(y)+"\n")
x=rs(50000,L[:25]); T.append(x+x[:-1]+"z"+"\n")
T.append(rs(99999,L)+"\n")
while len(T)<15:
    x=rs(random.randint(1,10),"abcd"); y=rs(len(x),"abcd"); T.append(x+y+"\n")
print(json.dumps(T))
