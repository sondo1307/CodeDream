import sys,random
t=int(sys.argv[1]); R=random.Random(9000+t)
n=[2,2,3,5,10,20,50,100,500,1000,2000,5000,5000,5000,5000][t-1]
if t==1: a=[0,0]
elif t==2: a=[1,3]
elif t==3: a=[-1,-3,5]
elif t==12: a=[R.randint(-10**9,10**9) for _ in range(n)]
elif t==13: a=[R.randint(-10**9,10**9)//3*3 for _ in range(n)]
elif t==14: a=[R.randint(-1000,1000) for _ in range(n)]
elif t==15: a=[10**9 if i%2 else -10**9 for i in range(n)]
else:
    m=[0,0,0,3,5,10,20,50,100,300,1000][t-1]
    a=[R.randint(-m,m) for _ in range(n)]
print(n); print(*a)
