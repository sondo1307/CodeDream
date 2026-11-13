a1,b1,a2,b2=map(int,input().split())
x=(b2-b1)/(a1-a2);y=a1*x+b1
print("%.6f %.6f"%(x,y))
