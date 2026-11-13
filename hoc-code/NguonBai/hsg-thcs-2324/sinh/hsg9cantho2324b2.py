import random,json
random.seed(321);T=[]
def t(a,k): T.append(f"{len(a)} {k}\n"+" ".join(map(str,a))+"\n")
t([1],1);t([5],3);t([10**9]*5,10**9);t([3,4,5],2);t([1]*10,10**9);t([1,1,1,10,1,1,1,1],4);t([2,2,2,2,2],7)
for _ in range(3): n=random.randint(5,1000);t([random.randint(1,100) for _ in range(n)],random.randint(1,2000))
n=27000
t([random.randint(1,10**9) for _ in range(n)],10**9)
t([random.randint(1,10**4) for _ in range(n)],random.randint(10**6,10**8))
t([1]*n,10**9);t([10**9]*n,10**9-1)
t([random.randint(1,100) for _ in range(n)],5*10**6)
print(json.dumps(T))
