import sys,random
t=int(sys.argv[1]);random.seed(5200+t)
if t==0: a=[5]
elif t==1: a=[1,2]
elif t==2: a=[3,3,3,3,3]
elif t==3: a=list(range(1,11))
elif t==4: a=list(range(10,0,-1))
elif t==5: a=[1,9,9,9,1,9,9,9,1]
elif t<11: a=[random.randint(1,random.choice([3,100000])) for _ in range(random.randint(1,30))]
elif t<13: a=[random.randint(1,100000) for _ in range(random.randint(1000,5000))]
elif t==13: a=[random.randint(1,100000) for _ in range(45000)]
else: a=[random.randint(1,9) for _ in range(100000)]
print(len(a));print(*a)
