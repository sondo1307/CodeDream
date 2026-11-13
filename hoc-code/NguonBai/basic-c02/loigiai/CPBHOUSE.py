import sys
d=sys.stdin.read().split()
n=int(d[0]); s=d[1] if len(d)>1 else ''
s=s[:n]
ans=0;i=0
while i<len(s):
    j=i
    while j<len(s) and s[j]==s[i]: j+=1
    ans+=(j-i)//2; i=j
print(ans)
