import random, json
random.seed(17)
N = 10**6
s = bytearray([1])*(N+1); s[0]=s[1]=0
for i in range(2, 1001):
    if s[i]: s[i*i::i] = bytearray(len(range(i*i, N+1, i)))
pr = [i for i in range(N+1) if s[i]]
def rnd(maxv):
    r = random.random()
    if r < 0.35:
        p = random.choice([q for q in pr if q*q <= maxv] or [2]); return p*p
    if r < 0.5:
        x = random.randint(2, int(maxv**0.5)); return x*x
    return random.randint(1, maxv)
T = ['5\n4 5 6 9 25\n','1\n1\n','1\n4\n','1\n999966000289\n','1\n1000000000000\n','3\n2 3 8\n','4\n16 49 121 169\n']
for maxv, n in [(100,20),(10**4,50),(10**6,100),(10**12,200),(10**12,1000),(10**9,500),(10**12,20000),(10**6,20000)]:
    xs = [rnd(maxv) for _ in range(n)]
    T.append('%d\n%s\n' % (n, ' '.join(map(str, xs))))
print(json.dumps(T))
