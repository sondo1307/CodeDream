import sys,random
t=int(sys.argv[1]);random.seed(5500+t)
U="ABCDEFGHIJKLMNOPQRSTUVWXYZ"
if t==0: s,k="A",1
elif t==1: s,k="A",2
elif t==2: s,k="AAAA",1
elif t==3: s,k="AAAA",2
elif t==4: s,k="ABAB",3
elif t==5: s,k="ABCABC",3
elif t<12:
    s="".join(random.choice(U[:random.choice([2,3,26])]) for _ in range(random.randint(1,100)))
    k=random.randint(1,len(s)+2)
elif t==12: s,k="ABC"*33,33
elif t==13: s="".join(random.choice(U) for _ in range(100));k=100
else: s="".join(random.choice(U) for _ in range(100));k=1000000
print(k);print(s)
