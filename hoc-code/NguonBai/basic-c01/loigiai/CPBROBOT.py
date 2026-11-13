import sys
data=sys.stdin.buffer.read().split()
n,d=int(data[0]),int(data[1]); v=list(map(int,data[2:2+n]))
cnt=0
for i in range(n):
    vi=v[i]
    for j in range(i):
        vj=v[j]
        # i starts later; finishes strictly earlier: i + d/vi < j + d/vj
        if (i-j)*vi*vj + d*vj < d*vi: cnt+=1
print(cnt)
