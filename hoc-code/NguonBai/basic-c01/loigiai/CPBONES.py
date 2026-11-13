import sys
N=int(sys.stdin.read().split()[0])
L=2*N-1
out=[];carry=0
for i in range(L):
    v=min(i+1,L-i)+carry
    out.append(v%10);carry=v//10
while carry:
    out.append(carry%10);carry//=10
sys.stdout.write(''.join(map(str,reversed(out)))+'\n')
