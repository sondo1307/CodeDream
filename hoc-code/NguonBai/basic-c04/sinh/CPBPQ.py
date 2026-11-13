import sys,random
t=int(sys.argv[1]); R=random.Random(9300+t)
m=[1,1,3,10,20,50,100,1000,5000,20000,25000,25000,25000,25000,25000][t-1]
V=[5,5,5,3,10,10,100,1000,10**9,10,1000,10**9,10**9,5,0][t-1]
pm=[0,1,0.3,0.3,0.3,0.2,0.3,0.2,0.2,0.3,0.1,0.02,0.0,0.05,0.5][t-1]
L=[]
for _ in range(m):
    if t==1: L.append("-")
    elif R.random()<pm: L.append("-")
    else: L.append("+%d"%R.randint(0,V))
print('\n'.join(L))
