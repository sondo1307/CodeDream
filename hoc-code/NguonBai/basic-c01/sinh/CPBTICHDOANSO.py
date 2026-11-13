import random,json
random.seed(32)
T=['1 5 2 2\n','1 1000 15 15\n','500 1000 1 1\n','11 11 2 2\n','999 1000 3 3\n','1 20 15 15\n','97 101 5 5\n','1 10 1 15\n','100 1000 10 7\n','2 3 1 1\n']
while len(T)<15:
    a=random.randint(1,1000);b=random.randint(a,1000);P=1
    for x in range(a,b+1):P*=x
    L=len(str(P))
    if L<2: continue
    T.append('%d %d %d %d\n'%(a,b,random.randint(1,min(15,L)),random.randint(1,min(15,L))))
print(json.dumps(T))
