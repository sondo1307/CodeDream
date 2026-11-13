import sys
n=int(sys.stdin.read().split()[0])
def p(x):
    if x<2: return False
    if x%2==0: return x==2
    i=3
    while i*i<=x:
        if x%i==0: return False
        i+=2
    return True
while not p(n): n+=1
print(n)
