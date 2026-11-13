import sys
d=sys.stdin.read().split(); a,b=d[0],d[1]
ka=(len(a),a); kb=(len(b),b)
print('<' if ka<kb else ('>' if ka>kb else '='))
