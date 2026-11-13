n=int(input())
def ip(x):
    i=2
    while i*i<=x:
        if x%i==0: return False
        i+=1
    return x>1
while not ip(n): n-=1
print(n)
