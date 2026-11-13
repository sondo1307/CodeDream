import sys
d=list(map(int,sys.stdin.buffer.read().split()))
dd,m,y,k=d[:4]
leap=(y%4==0 and y%100!=0) or y%400==0
L=[31,29 if leap else 28,31,30,31,30,31,31,30,31,30,31][m-1]
w=k-2  # 0=Mon..6=Sun
w1=(w-(dd-1))%7
fm=1+(0-w1)%7
wl=(w1+L-1)%7
ls=L-(wl-6)%7
print(L);print(fm);print(ls);print(w1+2);print(wl+2)
