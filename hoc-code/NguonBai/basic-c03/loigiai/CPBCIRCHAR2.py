import sys
d=sys.stdin.read().split();k=int(d[0]);s=d[1];n=len(s);t=s+s
A=sorted(set(t[i:i+n] for i in range(n)))
print(A[k-1] if 1<=k<=len(A) else -1)
