import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]); h=list(map(int,d[1:1+n]))
days=0
while True:
    nh=[h[0]]+[h[i] for i in range(1,len(h)) if h[i]>h[i-1]]
    if len(nh)==len(h): break
    h=nh; days+=1
print(days)
