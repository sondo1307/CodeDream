import random,json
random.seed(208);T=[]
xu=[2,3,5]
while len(xu)<34: xu.append(xu[-1]+xu[-2]+xu[-3])
def t(a): T.append('%d\n%s\n'%(len(a),'\n'.join(map(str,a))))
t([1]);t([2]);t([2*10**9]);t([sum(xu)]);t([xu[-1]]);t(list(range(1,31)))
t(xu[:20]);t([sum(xu[:i]) for i in range(1,35)])
for _ in range(3): t([random.randint(1,2*10**9) for _ in range(200)])
t([random.randint(1,1000) for _ in range(1000)])
t([sum(random.sample(xu,random.randint(1,34))) for _ in range(1000)])
t([random.randint(1,2*10**9) for _ in range(1000)])
t([sum(random.sample(xu[:25],random.randint(1,25)))+random.randint(-2,2) for _ in range(1000)])
print(json.dumps(T))
