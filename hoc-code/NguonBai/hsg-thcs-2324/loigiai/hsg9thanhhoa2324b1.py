import sys
s=sys.stdin.read().split()[0]
r=[s[0]]
for ch in s[1:]:
    if ch.isupper(): r.append('_'+ch.lower())
    else: r.append(ch)
print(''.join(r))
