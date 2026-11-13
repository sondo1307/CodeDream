import random,json
random.seed(162);T=[]
def t(a,b): T.append('%d %d\n%s\n%s\n'%(len(a),len(b),' '.join(map(str,a)),' '.join(map(str,b))))
t([1],[1]);t([10**10],[1,10**10]);t([1,1,1],[1,2,3]);t([5,1,5],[5,6,7,11]);t([3,3],[3,3,4,4])
for _ in range(5):
    a=[random.randint(1,10) for _ in range(random.randint(1,10))];S=sum(a)
    t(a,sorted(random.randint(1,S) for _ in range(random.randint(1,12))))
a=[random.randint(1,10**10) for _ in range(10000)];S=sum(a);t(a,sorted(random.randint(1,S) for _ in range(10000)))
a=[1]*35000;t(a,list(range(1,35001)))
a=[10**10]*1000;t(a,sorted(random.randint(1,10**13) for _ in range(5000)))
a=[random.randint(1,100) for _ in range(25000)];S=sum(a);t(a,sorted(random.sample(range(1,S+1),25000)))
a=[random.randint(1,3) for _ in range(50)];S=sum(a);t(a,list(range(1,S+1)))
print(json.dumps(T))
