import sys
line=sys.stdin.readline().rstrip('\r\n')
best=''
for w in line.split(' '):
    if w and len(w)>=len(best): best=w
print(len(best)); print(best)
