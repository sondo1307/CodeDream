import random,json
random.seed(104);T=[]
def gen(n, maxc, V, tot_limit=60000):
    # ensures size>=2 before step 2, size<=1e5
    days=[]; sz=0
    for d in range(n):
        need=max(0,2-sz)
        c=random.randint(need,max(need,maxc))
        days.append([random.randint(0,V) for _ in range(c)]); sz+=c-2
    return days
def t(days): T.append('%d\n'%len(days)+''.join(' '.join(map(str,[len(x)]+x))+'\n' for x in days))
t([[1,2]]);t([[0,10**9]]);t([[5,5,5],[],[]][:1]+[[5]]);t([[3,3,3,3],[],[7,7]])
t([[1,2,3],[1,1],[10,5,5,1],[],[2]])
for _ in range(5):
    t(gen(random.randint(1,10),4,20))
t(gen(8000,4,10**9))
t([[random.randint(0,10**9) for _ in range(15000)]]+[[] for _ in range(7499)])
t(gen(35000,2,5))
t(gen(5000,6,0))
t(gen(20000,3,10**5))
print(json.dumps(T))
