# Sinh test cho mpcal: so 1 chu so thap phan, tranh ket qua "nua" khi lam tron va -0.00
import json, random
random.seed(1)

P = [('1.2','3.4','+'),('1.2','3.4','-'),('1.2','3.4','*'),('1.2','3.4','/'),('1000','1000','*'),('-1000','0.1','/'),('0','5','+'),('5','5','-'),('-1000','-1000','+'),('7','3','/'),('2.5','-4','*'),('-7.5','2','/'),('10','3','/')]
def ok(a, b, c):
    a, b = float(a), float(b)
    r = {'+': a+b, '-': a-b, '*': a*b, '/': a/b if b else None}[c]
    if r is None: return False
    if abs(r) < 0.005: return r == 0 and not (str(r).startswith('-'))
    f = abs(r) * 100 - int(abs(r) * 100)
    return abs(f - 0.5) > 1e-6
while len(P) < 15:
    a = '%.1f' % (random.randint(-10000, 10000) / 10); b = '%.1f' % (random.randint(-10000, 10000) / 10); c = random.choice('+-*/')
    if ok(a, b, c): P.append((a, b, c))
print(json.dumps(['%s\n%s\n%s\n' % p for p in P]))
