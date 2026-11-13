import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

ns=[1,2,3,4,10000,10000,5,20,100,1000,5000,10000,3,9,6]
n=ns[i]
if i==4: a=[10000]*n
elif i==5: a=[R(1,10000) for _ in range(n)]
elif i==12: a=[1,100,1]
elif i==14: a=[5,5,5,5,5,5]
else: a=[R(1,[10,100,10000][i%3]) for _ in range(n)]
print(n);print(*a)
