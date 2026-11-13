v=list(map(int,input().split()))
print(abs(sum(x for x in v if x%2)-sum(x for x in v if x%2==0)))
