import sys
def main():
    d=sys.stdin.buffer.read().split(); n=int(d[0]); s=int(d[1])
    v=list(map(int,d[2:2+2*n:2])); l=list(map(int,d[3:3+2*n:2]))
    idx=sorted(range(n),key=v.__getitem__); c=0
    for i in idx:
        if v[i]<=s: s+=l[i]; c+=1
        else: break
    print(c)
main()
