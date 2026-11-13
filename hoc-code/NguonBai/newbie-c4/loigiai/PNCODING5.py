import sys
p=sys.stdin.readline().strip(); i=0; r=[]
while i<len(p):
    l=3 if p[i]=='1' else 2
    r.append(chr(int(p[i:i+l]))); i+=l
print(''.join(r))
