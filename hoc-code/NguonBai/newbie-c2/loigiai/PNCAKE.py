n=int(input())
if n<=5:p=100000
elif n<=10:p=90000
elif n<=20:p=85000
elif n<=50:p=80000
elif n<=100:p=72000
else:p=70000
print(n*p)
