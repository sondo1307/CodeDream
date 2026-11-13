import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=list(map(int,d[1:1+n]))
piles=[];tops=[]
for i,x in enumerate(a):
    bi=-1
    for k in range(len(tops)):
        if tops[k]>x and (bi<0 or tops[k]<tops[bi]): bi=k
    if bi<0: piles.append([i+1]); tops.append(x)
    else: piles[bi].append(i+1); tops[bi]=x
out=[str(len(piles))]+[' '.join(map(str,p)) for p in piles]
print('\n'.join(out))
