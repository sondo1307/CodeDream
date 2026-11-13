import random,json
random.seed(187);T=[]
def t(d,k): T.append('%d %d\n%s\n'%(len(d),k,' '.join(map(str,d))))
def arr(n,M): return sorted(random.sample(range(1,M),n))
t([5],1);t([1,31999],1);t([1,31999],2);t([1,2,3,4,5],2);t([10,20,30,40],2);t([1,2,3],3)
for n,k,M in [(6,2,30),(8,3,50),(10,3,100),(12,4,40),(20,5,1000)]:
    t(arr(n,M),k)
t(arr(200,32000),30);t(arr(200,32000),1);t(list(range(1,201)),7);t(arr(200,500),30)
print(json.dumps(T))
