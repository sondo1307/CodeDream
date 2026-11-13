import sys, random, json
random.seed(296)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
for s in ['a','ab','aaaaaaaaaaaaaaaaaaaa','abcdefghijklmnopqrst','aabbccddeeffgghhiijj','abababababababababab','zzzzzzzzzzy']: T.append(s+'\n')
while len(T)<15:
    L=R(1,20); al='abcdefghijklmnopqrstuvwxyz'[:R(1,8)]; T.append(''.join(random.choice(al) for _ in range(L))+'\n')
print(json.dumps(T))
