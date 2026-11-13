import sys,random
t=int(sys.argv[1]);random.seed(6000+t)
if t==0: a=[1,2]
elif t==1: a=[2,1]
elif t==2: a=[3,3]
elif t==3: a=[5]*8
elif t==4: a=[1,2,3,4,5,6,7,8]
elif t==5: a=[8,7,6,5,4,3,2,1]
elif t==6: a=[1,5,2,1,9,9]
elif t<12:
    n=2*random.randint(1,20);m=random.choice([3,10,100000])
    a=[random.randint(1,m) for _ in range(n)]
elif t==12: a=[random.randint(1,100000) for _ in range(10000)]
elif t==13: a=sorted(random.randint(1,100000) for _ in range(10000))
else: a=[random.randint(1,50) for _ in range(5000)]+[random.randint(51,100000) for _ in range(5000)]
print(len(a));print(*a)
