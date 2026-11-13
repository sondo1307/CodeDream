import random,json
random.seed(320);T=[]
def t(a,k): T.append(f"{len(a)} {k}\n"+" ".join(map(str,a))+"\n")
t([1],1);t([1000],1);t([5,5,5,5],2);t([1,2,3,4,5],5);t([9,8,7,6],1);t([1000]*100,100);t([1]*100,37)
for _ in range(7): n=random.randint(1,100);t([random.randint(1,1000) for _ in range(n)],random.randint(1,n))
t(list(range(100,0,-1)),50)
print(json.dumps(T))
