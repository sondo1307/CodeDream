import sys
def main():
    s=sys.stdin.read().split()[0];n=len(s)
    f=[[0]*(n+1) for _ in range(n+1)]  # f[i][j] count for s[i:j]
    for i in range(n-1,-1,-1):
        f[i][i+1]=1
        for j in range(i+2,n+1):
            v=f[i+1][j]+f[i][j-1]-f[i+1][j-1]
            if s[i]==s[j-1]: v+=f[i+1][j-1]+1
            f[i][j]=v
    print(f[0][n])
main()
