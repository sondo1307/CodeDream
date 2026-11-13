import sys
s=sys.stdin.readline().strip();L=[];R=[]
for c in s:
    if c=='-':
        if L:L.pop()
    elif c=='<':
        if L:R.append(L.pop())
    elif c=='>':
        if R:L.append(R.pop())
    else:L.append(c)
print(''.join(L)+''.join(reversed(R)))
