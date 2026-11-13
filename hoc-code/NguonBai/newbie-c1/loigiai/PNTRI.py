import math
a,b,c=map(int,input().split())
p=(a+b+c)/2
print("%.2f"%math.sqrt(p*(p-a)*(p-b)*(p-c)))
