import sys
d=sys.stdin.read().split();n=int(d[0]);s=d[1][:n];t=s+s
sys.stdout.write("\n".join(sorted(t[i:i+n] for i in range(n)))+"\n")
