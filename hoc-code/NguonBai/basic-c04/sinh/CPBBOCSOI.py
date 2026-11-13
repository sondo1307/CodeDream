import sys,random
t=int(sys.argv[1]); R=random.Random(9500+t)
n=[2,2,3,4,5,10,50,100,1000,5000,20000,30000,40000,40000,40000][t-1]
V=[1,10000,3,7,10,100,10000,5,1000,10000,10000,10000,10000,1,10000][t-1]
a=[R.randint(1,V) for _ in range(n)]
if t==15: a=[10000]*n
print(n); print(*a)
