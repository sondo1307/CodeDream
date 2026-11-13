import random,json
random.seed(178);T=[]
def t(a,k): T.append('%d %d\n%s\n'%(len(a),k,'\n'.join(map(str,a))))
t([1],1);t([29999],1);t([5,5,5],3);t([5,5,5],1);t([1,2,3,4,5],2);t([3,1,1,1],2)
for n in [5,10,20,100,1000]:
    t([random.randint(1,20) for _ in range(n)],random.randint(1,n))
t([random.randint(1,29999) for _ in range(30000)],1)
t([random.randint(1,29999) for _ in range(30000)],30000)
t([random.randint(1,29999) for _ in range(30000)],random.randint(1,30000))
t([29999]*30000,15000)
print(json.dumps(T))
