import random,json
random.seed(250);T=[]
def cr(a,b,c): return (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
def tri(R):
    while True:
        p=[(random.randint(-R,R),random.randint(-R,R)) for _ in range(3)]
        if cr(*p)!=0: return p
def nested(k,R):
    # build k nested triangles by shrinking toward centroid
    p=tri(R);res=[p]
    for _ in range(k-1):
        cx=sum(x for x,y in p)/3;cy=sum(y for x,y in p)/3;f=random.uniform(0.5,0.9)
        q=[(round(cx+(x-cx)*f),round(cy+(y-cy)*f)) for x,y in p]
        if cr(*q)==0: break
        res.append(q);p=q
    return res
def t(ts):
    s=set();u=[]
    for x in ts:
        k=tuple(sorted(x))
        if k not in s: s.add(k);u.append(x)
    T.append('%d\n%s'%(len(u),''.join('%d %d %d %d %d %d\n'%(a[0],a[1],b[0],b[1],c[0],c[1]) for a,b,c in u)))
T.append('5\n1 1 14 1 1 7\n2 3 7 3 2 9\n5 1 3 4 8 2\n-4 2 2 5 8 3\n7 6 9 8 9 2\n')
t([[(0,0),(1,0),(0,1)],[(5,5),(6,5),(5,6)]])
t([[(0,0),(10,0),(0,10)],[(0,0),(5,0),(0,5)]])
t([[(0,0),(10,0),(0,10)],[(1,1),(2,1),(1,2)],[(20,20),(21,20),(20,21)]])
t(nested(5,100))
for _ in range(3): t([tri(10) for _ in range(random.randint(5,15))])
t(nested(10,1000)+[tri(1000) for _ in range(30)])
t([tri(50) for _ in range(100)])
ts=[];[ts.extend(nested(random.randint(1,12),10000)) for _ in range(40)];t(ts)
t([tri(10000) for _ in range(1000)])
ts=[];[ts.extend(nested(random.randint(1,30),10**6)) for _ in range(50)];ts+=[tri(10**6) for _ in range(1000-len(ts))];random.shuffle(ts);t(ts[:1000])
t(nested(1000,10**8)+[tri(10**6) for _ in range(10)])
t([tri(3) for _ in range(40)])
print(json.dumps(T))
