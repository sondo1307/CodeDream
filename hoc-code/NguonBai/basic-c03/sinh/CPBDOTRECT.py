import sys,random
t=int(sys.argv[1]);random.seed(5300+t)
if t==0: L=[5]
elif t==1: L=[3,3,3]
elif t==2: L=[4,4,4,4]
elif t==3: L=[100,100,100,100,1,1]
elif t==4: L=[2,3,2,3,5]
elif t<11: L=[random.randint(1,random.choice([5,20,100])) for _ in range(random.randint(1,40))]
elif t<13: L=[random.randint(1,100) for _ in range(random.randint(300,1000))]
else: L=[random.randint(1,30) for _ in range(10000)]
out=[];i=0
while i<len(L):
    k=random.randint(1,6);seg=L[i:i+k];i+=k
    out.append((" "*random.randint(0,2))+(" "*random.randint(1,3)).join("."*x for x in seg))
print("\n".join(out))
