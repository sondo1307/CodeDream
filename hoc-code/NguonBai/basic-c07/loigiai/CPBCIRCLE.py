import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);v=list(map(int,d[1:]))
    pts=[]
    for i in range(2*n):
        x=v[2*i];y=v[2*i+1];pts.append((x*x+y*y,1 if i<n else -1))
    pts.sort()
    bal=0;i=0;m=len(pts)
    while i<m:
        j=i
        while j<m and pts[j][0]==pts[i][0]:
            bal+=pts[j][1];j+=1
        if bal==0:
            print("%.6f"%(pts[i][0]**0.5));return
        i=j
main()
