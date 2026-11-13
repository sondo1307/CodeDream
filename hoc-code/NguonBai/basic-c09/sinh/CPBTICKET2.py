import sys, random
t = int(sys.argv[1]); random.seed(22700 + t)
P = [1,1,2,2,3,5,10,20,100,500,2000,2000,2000,2000,7]
n = P[t-1]
tt = [random.randint(1, 10**5) for _ in range(n)]
r = [random.randint(1, 10**5) for _ in range(n-1)]
if t == 2: tt = [10**5]
if t == 3: tt = [5, 5]; r = [100]
if t == 4: tt = [5, 5]; r = [3]
if t == 12: tt = [10**5]*n; r = [10**5]*(n-1)       # never pair
if t == 13: tt = [10**5]*n; r = [1]*(n-1)
if t == 14: r = [tt[i]+tt[i+1]-random.randint(0,3) for i in range(n-1)]
if t == 15: tt = [3,3,3,3,3,3,3]; r = [5,7,5,7,5,7]
r = [max(1, min(10**5, x)) for x in r]
print(n); print(*tt); print(*r)
