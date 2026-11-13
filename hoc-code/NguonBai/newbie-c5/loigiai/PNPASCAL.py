n=int(input());row=[1];o=[]
for i in range(n):
    o.append(' '.join(map(str,row)));row=[1]+[row[j]+row[j+1] for j in range(len(row)-1)]+[1]
print('\n'.join(o))
