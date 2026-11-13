import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(279)
P=string.ascii_letters+D+"!#$%&*+-./:;<=>?@_"
for s in ["a","aaaa","abc","abcabcabc","zyxwvzyx","1122334455","AaBbAa"]: T.append(s+"\n")
T.append(rs(1000,P)+"\n"); T.append(rs(1000,"ab")+"\n"); T.append(rs(1000,L+U+D)+"\n")
for _ in range(5): T.append(rs(random.randint(1,40),L+D)+"\n")
print(json.dumps(T))
