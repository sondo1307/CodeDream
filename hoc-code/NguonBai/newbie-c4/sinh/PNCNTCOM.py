import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(290)
P=string.ascii_letters+D+"!#%&*+-./:;<=>?@_"
for a,b in [("a","a"),("a","b"),("abcdabc223","dbcgh34"),("aaaa","aa"),("Aa","aA"),("abc","ABC")]: T.append(a+"\n"+b+"\n")
T.append(rs(1000,P)+"\n"+rs(1000,P)+"\n")
T.append(rs(1000,L)+"\n"+rs(1000,U)+"\n")
T.append(rs(1000,"ab")+"\n"+rs(1000,"bc")+"\n")
while len(T)<15: T.append(rs(random.randint(1,30),L+D)+"\n"+rs(random.randint(1,30),L+D)+"\n")
print(json.dumps(T))
