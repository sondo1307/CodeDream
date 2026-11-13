import random, json
random.seed(23)
D = '0123456789ABCDEF'
def rx(L):
    while True:
        s = random.sample(D, L)
        if s[0] != '0': return ''.join(s)
def rn():
    n = 0
    while n == 0: n = random.randint(-10**5, 10**5)
    return n
T = ['3 FEDCBA95\n-2 FEDCBA94\n','1 FEDCBA97\n','-1 FEDCBA97\n','1 FEDCBA90\n','-1 FEDCBA89\n','-1 FEDCB987\n','100000 FEDCBA98\n',
     '1 10\n','-1 FEDCBA9\n','-2 F\n','1 F\n-1 E\n','-100000 1\n']
for k in range(3):
    lines = []
    for _ in range(random.randint(5, 200)):
        L = random.choice([5, 6, 7, 8, 8, 8])
        lines.append('%d %s' % (rn(), rx(L)))
    T.append('\n'.join(lines) + '\n')
print(json.dumps(T))
