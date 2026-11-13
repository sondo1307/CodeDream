import sys,math
n=int(sys.stdin.read().split()[0])
a=math.isqrt(n)
while n%a: a-=1
print(a,n//a)
