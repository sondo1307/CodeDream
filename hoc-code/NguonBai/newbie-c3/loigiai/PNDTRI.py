n=int(input())
r=[]
for i in range(n+1): r.append('*'*(2*i+1))
for i in range(n-1,-1,-1): r.append('*'*(2*i+1))
print('\n'.join(r))
