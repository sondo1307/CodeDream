import sys,random
t=int(sys.argv[1]); R=random.Random(8700+t)
M=2*10**9
def noap(n):
    # numbers with base-3 digits 0/1 have no 3-term AP
    xs=[]
    for k in range(n):
        v=0; p=1; kk=k
        while kk: v+=(kk&1)*p; kk>>=1; p*=3
        xs.append(v)
    return xs
if t==1: a=[5]
elif t==2: a=[1,2]
elif t==3: a=[3,3,3]
elif t==4: a=[1,2,4]
elif t==5: a=[-M,0,M]
elif t==6: a=[5,1,3,1,5]
elif t==7: a=[R.randint(-10,10) for _ in range(8)]
elif t==8: a=[R.randint(-100,100) for _ in range(30)]
elif t==9: a=[R.randint(-M,M) for _ in range(200)]
elif t==10: a=[x*2-M for x in noap(1000)]
elif t==11: a=[R.randint(-M,M) for _ in range(5000)]
elif t==12: xs=noap(5000); a=[x-1000000 for x in xs]; R.shuffle(a)
elif t==13:
    xs=noap(4999); a=xs+[2*xs[-1]-xs[-2]]; R.shuffle(a)
elif t==14: a=[7]*5000
else: a=[R.randint(-1000,1000)*2 for _ in range(5000)]
print(len(a)); print(*a)
