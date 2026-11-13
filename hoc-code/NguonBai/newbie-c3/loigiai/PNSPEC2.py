import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);c=0
for t in d[1:n+1]:
    x=int(t)
    if x>0 and x%sum(t[i]-48 for i in range(len(t)))==0: c+=1
print(c)
