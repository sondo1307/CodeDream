import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
NEG=-10**30;b1=4*a[0];b2=NEG;b3=NEG
for x in a[1:]:
    if b2!=NEG and b2+2024*x>b3:b3=b2+2024*x
    if b1+8*x>b2:b2=b1+8*x
    if 4*x>b1:b1=4*x
print(b3)
