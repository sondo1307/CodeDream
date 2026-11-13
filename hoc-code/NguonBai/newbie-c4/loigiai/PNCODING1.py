import sys
d=sys.stdin.read().split(); n=int(d[0])
print(''.join(' ' if int(x)==27 else chr(96+int(x)) for x in d[1:1+n]))
