a,b,x,y=map(int,input().split())
c=lambda p,q:(p+q-1)//q if q else 0
print(c(a,x)+c(b,y))
