import random,json
random.seed(125);T=[]
def t(a):T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
R=random.randint
t([1,1]);t([0,0]);t([9,9]);t([0,2]);t([2,0,0,1]);t([1]*10);t([0,1,2]*5)
t([R(0,2) for _ in range(30)]);t([R(0,9) for _ in range(100)]);t([R(0,3) for _ in range(1000)])
t([1]*140000);t([R(0,2) for _ in range(140000)]);t([R(0,9) for _ in range(140000)])
t([random.choice([0,2]) for _ in range(140000)]);t([0]*140000)
print(json.dumps(T))
