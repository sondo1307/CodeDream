import sys,random
t=int(sys.argv[1]); R=random.Random(9100+t)
n=[1,2,2,4,10,30,100,1000,5000,10000,20000,25000,25000,25000,25000][t-1]
k=[2,2,2,2,3,3,4,4,6,6,8,10,10,26,3][t-1]
let='ABCDEFGHIJKLMNOPQRSTUVWXYZ'[:k]
L=[]
for i in range(n):
    if t==2: L.append(["MIAMI FL","FLINT MI"][i])
    elif t==3: L.append(["AAB AA","AAC AA"][i])
    else:
        ln=R.randint(2,10)
        name=''.join(R.choice(let) for _ in range(2))+''.join(R.choice('ABCDEFGHIJKLMNOPQRSTUVWXYZ') for _ in range(ln-2))
        st=''.join(R.choice(let) for _ in range(2))
        L.append(f"{name} {st}")
print(n); print('\n'.join(L))
