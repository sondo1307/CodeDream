n=int(input())
if n>=48:
    r=(-n)%5
    if r<3:n+=r
print(n)
