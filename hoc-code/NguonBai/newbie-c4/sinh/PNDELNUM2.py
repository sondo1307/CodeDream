import sys, random, json
random.seed(298)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
T.append('0\n5\n'); T.append('0\n1203\n'); T.append('3\n1000\n'); T.append('2\n10200\n'); T.append('4\n99999\n'); T.append('1\n10\n')
T.append('5\n100200300\n'); T.append('3\n123456789\n'); T.append('3\n987654321\n')
T.append('98\n'+'9'+''.join(str(R(0,9)) for _ in range(98))+'\n')
while len(T)<15:
    L=R(2,99); s=str(R(1,9))+''.join(random.choice('0001234567899') for _ in range(L-1)); T.append('%d\n%s\n'%(R(0,L-1),s))
print(json.dumps(T))
