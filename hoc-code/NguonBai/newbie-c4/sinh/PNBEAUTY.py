import sys, random, json
random.seed(297)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
for s in ['a','ab','abc','aaaa','abcdefghijklmnopqrstuvwxyz','aabbcc','zzzzzzzzyx']: T.append(s+'\n')
while len(T)<13:
    L=R(1,300); al='abcdefghijklmnopqrstuvwxyz'[:R(1,26)]; T.append(''.join(random.choice(al) for _ in range(L))+'\n')
T.append(''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(100000))+'\n')
T.append(''.join(random.choice('aaaaabbbbcccd') for _ in range(100000))+'\n')
print(json.dumps(T))
