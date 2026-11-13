import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(292)
for a,b in [("codedreamcodedream","code"),("codedream","true"),("a","a"),("a","ab"),("abc","abc"),("abababab","abab"),("aaaaa","aa"),("ab","b")]: T.append(a+" "+b+"\n")
T.append("a"*100+" "+"a"*100+"\n"); T.append("a"*100+" a\n"); T.append("ab"*50+" ba\n")
while len(T)<15: T.append(rs(100,"ab")+" "+rs(random.randint(1,3),"ab")+"\n")
print(json.dumps(T))
