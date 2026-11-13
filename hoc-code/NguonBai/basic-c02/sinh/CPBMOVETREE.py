import random,json
random.seed(47);T=[]
def t(g,tt): T.append('%d %d %d\n'%(len(g),len(g[0]),tt)+''.join(' '.join(map(str,r))+'\n' for r in g))
t([[1,1],[1,1]],2);t([[1,2],[2,1]],2);t([[0,0],[0,0]],2);t([[5,5,5],[0,0,0]],3);t([[1,1,1],[1,1,1],[1,1,1]],4)
t([[1,2,3],[1,2,3],[1,2,3]],3);t([[100]*100 for _ in range(100)],100)
for _ in range(5):
    m=random.randint(2,12);n=random.randint(2,12);k=random.randint(1,4)
    t([[random.randint(0,k) for _ in range(n)] for _ in range(m)],random.randint(2,4))
t([[random.randint(0,3) for _ in range(100)] for _ in range(100)],3)
t([[random.randint(0,100) for _ in range(100)] for _ in range(100)],2)
t([[random.choice([1,1,1,2]) for _ in range(100)] for _ in range(100)],5)
print(json.dumps(T))
