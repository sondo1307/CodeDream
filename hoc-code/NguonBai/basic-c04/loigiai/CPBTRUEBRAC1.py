import sys
def ok(s):
    b=0
    for c in s:
        if c=='(':b+=1
        elif c==')':
            b-=1
            if b<0:return False
    return b==0
L=sys.stdin.read().split('\n');n=int(L[0])
print('\n'.join('YES' if ok(L[1+i].strip()) else 'NO' for i in range(n)))
