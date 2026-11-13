import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(280)
def tx(nw,ml,sp):
    return " "*random.randint(0,sp)+(" "*random.randint(1,sp)).join(rs(random.randint(1,ml),L+U) for _ in range(nw))+" "*random.randint(0,sp)
for s in ["a","A","   coDE      DREAMS","HELLO WORLD","hello","  x  ","aBc DeF gHi"]: T.append(s+"\n")
T.append(tx(20000,3,2)+"\n")
w=[]; 
T.append(" "*50+tx(1,99000,1).strip()+" "*50+"\n")
for _ in range(6): T.append(tx(random.randint(1,10),8,5)+"\n")
print(json.dumps(T))
