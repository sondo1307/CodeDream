import sys
sys.set_int_max_str_digits(0)
a,b,m,n=map(int,sys.stdin.read().split()[:4])
P=1
for x in range(a,b+1):P*=x
s=str(P)
print(s[:m],s[-n:])
