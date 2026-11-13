import sys
def isprime(x):
    if x < 2: return False
    if x % 2 == 0: return x == 2
    i = 3
    while i * i <= x:
        if x % i == 0: return False
        i += 2
    return True
s = sys.stdin.read().split()[0]
vals = []
for i in range(len(s)):
    for j in range(i + 1, len(s) + 1):
        vals.append(int(s[i:j]))
cnt = 0
seen = set()
for v in vals:
    if v not in seen:
        seen.add(v)
        if isprime(v): cnt += 1
print(cnt if cnt else "NO PRIMES")
