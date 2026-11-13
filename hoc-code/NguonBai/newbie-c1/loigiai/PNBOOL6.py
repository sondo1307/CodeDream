v=list(map(int,input().split()));print(sum(v[i]==v[j] for i in range(4) for j in range(i+1,4)))
