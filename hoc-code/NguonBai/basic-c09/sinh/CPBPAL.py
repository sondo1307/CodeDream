import random,json
random.seed(253);T=[]
R=lambda n,al:''.join(random.choice(al) for _ in range(n))
for s in ['IOICAMP','A','AB','AA','ABA','ABCDEFGHIJKLMNOPQRSTUVWXYZ',R(10,'AB'),R(20,'ABC'),R(50,'ABCDE'),R(120,'AB'),'A'*120,R(120,'ABCDEFGHIJKLMNOPQRSTUVWXYZ'),'AB'*60,R(119,'XYZ'),R(80,'RACE')]:
    T.append(s+'\n')
print(json.dumps(T))
