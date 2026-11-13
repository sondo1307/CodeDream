import random,json
random.seed(246);T=[]
def t(a,one=False): T.append(('%d %s\n' if one else '%d\n%s\n')%(len(a),' '.join(map(str,a))))
t([1,3,4,3,2,2,3],True);t([5]);t([2,2,2,2]);t([1,2,1,2,1,2]);t([1,2,3,4,5,6]);t([i%2+1 for i in range(50)])
for n,k in [(8,3),(15,4),(25,5),(40,3),(50,2),(50,6),(50,50)]: t([random.randint(1,k) for _ in range(n)])
t([1,2,3,4,5,4,3,2,1]);t(list(range(1,26))+list(range(25,0,-1)))
print(json.dumps(T))
