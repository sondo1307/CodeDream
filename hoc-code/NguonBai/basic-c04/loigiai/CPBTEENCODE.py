import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);m={};i=1
for _ in range(n):m[d[i+1]]=d[i];i+=2
k=int(d[i]);i+=1
print('\n'.join(m[w].decode() if w in m else 'NOT FOUND' for w in d[i:i+k]))
