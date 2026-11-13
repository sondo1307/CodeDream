import sys
s=sys.stdin.readline().strip()
out=[];i=0;n=len(s)
while i<n:
    j=i
    while j<n and s[j]==s[i]: j+=1
    c=j-i
    out.append((str(c) if c>1 else '')+s[i]); i=j
print(''.join(out))
