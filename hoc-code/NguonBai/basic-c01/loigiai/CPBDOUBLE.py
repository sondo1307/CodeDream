import sys
M,N=map(int,sys.stdin.read().split()[:2])
q,r=divmod(M,N)
if r==0:
    print(q)
else:
    digs=[];pos={}
    while r and r not in pos:
        pos[r]=len(digs)
        r*=10;digs.append(str(r//N));r%=N
    if r==0:
        print(str(q)+','+''.join(digs))
    else:
        i=pos[r]
        print(str(q)+','+''.join(digs[:i])+'('+''.join(digs[i:])+')')
