import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

ns=[1,2,7,10000,10000,10,100,1000,5000,10000,30,3,50,500,10000]
n=ns[i]
if i in (3,14): L=sorted(random.sample(range(1,10**9//10000),3))
elif i%3==0: L=[1,2,3]
else:
  L=sorted(random.sample(range(1,[10,100,1000][i%3]+3),3))
C=sorted(random.sample(range(1,[10,1000,10**9][i%3]),3))
if i==4: L=[100000,200000,300000];C=[10**9-2,10**9-1,10**9]
p=[0]
for _ in range(n-1):
  g=R(0,L[2]) if i!=4 else L[2]
  if i==12: g=R(0,1)
  p.append(p[-1]+g)
s=R(1,n);t=R(1,n)
if i in (3,4,9): s,t=1,n
if i==14: s,t=n,1
if i==11: s=t=2
print(*L,*C);print(n);print(s,t)
if n>1: print('\n'.join(map(str,p[1:])))
