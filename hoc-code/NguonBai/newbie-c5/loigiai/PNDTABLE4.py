n=int(input());o=[];v=n*n
for i in range(n):
    o.append(' '.join(str(v-j) for j in range(n)));v-=n
print('\n'.join(o))
