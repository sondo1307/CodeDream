import sys,random
t=int(sys.argv[1]);random.seed(4900+t)
if t==0: a=[1,2,3]
elif t==1: a=[-5,-4,-3]
elif t==2: a=[0,0,0,0]
elif t==3: a=[-1000,-1000,1,2,1000]
elif t==4: a=[-1000]*5+[1000]*5
elif t==5: a=[-7,0,-3,0]
elif t==6: a=[-1,-2,-3,-4,-5,0]
elif t==7: a=[7]*10
elif t==8: a=[-10,-9,1,2,3]
elif t<13: a=[random.randint(-1000,1000) for _ in range(random.randint(3,50))]
else: a=[random.randint(-1000,1000) for _ in range(60000)]
print(len(a));print(*a)
