import sys, random, json
random.seed(359)
T = []
def arr(a): return " ".join(map(str,a))
def mat(m,n,f): return "%d %d\n%s"%(m,n,"".join(arr(f(i,j) for j in range(n))+"\n" for i in range(m)))
T.append(mat(1,1,lambda i,j:-5)); T.append(mat(1,1,lambda i,j:10**9)); T.append(mat(1,5,lambda i,j:3)); T.append(mat(5,1,lambda i,j:-10**9))
T.append(mat(3,3,lambda i,j:0)); T.append(mat(1000,2,lambda i,j:10**9)); T.append(mat(2,4,lambda i,j:-10**9 if j<3 else 10**9))
for m,n,V in [(3,4,10),(5,5,2),(10,10,10**9),(20,50,10**9),(100,100,10**9),(150,150,3),(50,300,10**9),(300,40,1)]:
    T.append(mat(m,n,lambda i,j:random.randint(-V,V)))
print(json.dumps(T))
