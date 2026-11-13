import sys, random, json
random.seed(294)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
for s in ['1','9','10','100000','5005','987654321','11111','1234567890','10000000000000000000000000000000000000000000000001']: T.append(s+'\n')
T.append('9'*50+'\n')
while len(T)<15:
    L=R(2,50); T.append(str(R(1,9))+''.join(str(R(0,9)) for _ in range(L-1))+'\n')
print(json.dumps(T))
