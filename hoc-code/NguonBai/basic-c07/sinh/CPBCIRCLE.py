import random,json
random.seed(172);T=[]
def t(blue,red): T.append('%d\n%s\n'%(len(blue),'\n'.join('%d %d'%p for p in blue+red)))
def pts(n,R):
    s=set()
    while len(s)<2*n:
        p=(random.randint(-R,R),random.randint(-R,R))
        if p!=(0,0): s.add(p)
    s=list(s);random.shuffle(s);return s[:n],s[n:]
t([(1,0)],[(0,1)]);t([(1,0)],[(0,2)]);t([(10000,10000)],[(-10000,-10000)])
t([(3,4),(5,0)],[(0,5),(-4,-3)])
t([(1,0),(2,0),(3,0)],[(0,-1),(0,-2),(0,-3)])
for n,R in [(3,3),(5,4),(10,5),(20,10),(50,10000),(200,30),(1000,10000)]:
    t(*pts(n,R))
t(*pts(5000,10000));t(*pts(5000,100))
# nested: blue all inside, red outside
b=[(i,0) for i in range(1,2001)];r=[(0,i) for i in range(5000,7000)];t(b,r)
print(json.dumps(T))
