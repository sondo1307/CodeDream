import sys
a,b=sys.stdin.read().split()
h1=len(a)//2; h2=len(b)//2
print(len(a)+len(b))
print(abs(len(a)-len(b)))
print(a+b[::-1])
print(a[0]+b[0]+b[-1]+a[-1])
print(a[:h1]+b[h2:]+b[:h2][::-1]+a[h1:][::-1])
