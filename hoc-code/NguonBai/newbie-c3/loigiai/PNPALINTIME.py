import sys
h,m=map(int,sys.stdin.read().split()[:2])
t=h*60+m
while True:
    t=(t+1)%1440
    hh,mm=divmod(t,60)
    if ("%02d"%hh)[::-1]=="%02d"%mm:
        print(hh,mm);break
