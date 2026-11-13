import random, json
random.seed(21)
M = 2**31
T = ['4\n1 10\n45 48\n45 49\n45 50\n','1\n5 5\n','1\n0 %d\n' % M,'1\n%d 0\n' % M,'3\n0 1\n1 0\n7 9\n']
def mk(n, maxd):
    L = []
    for _ in range(n):
        x = random.randint(0, M); d = random.randint(0, maxd)
        y = x + d if x + d <= M else x - d
        if random.random() < 0.5: x, y = y, x
        L.append('%d %d' % (x, y))
    return '%d\n' % n + '\n'.join(L) + '\n'
T.append('30\n' + ''.join('0 %d\n' % d for d in range(30)))
T.append('20\n' + ''.join('%d 1000\n' % (1000 + k*k + e) for k in range(1, 8) for e in (-1, 0) if True)[:0] or '')
T.pop()
T.append('21\n' + ''.join('1000 %d\n' % (1000 + v) for k in range(1, 8) for v in (k*k-1, k*k, k*k+k)))
for n, md in [(10, 100), (50, 10**4), (100, 10**6), (200, M), (1000, M), (2000, 100), (12000, M), (12000, 10**5)]:
    T.append(mk(n, md))
print(json.dumps(T))
