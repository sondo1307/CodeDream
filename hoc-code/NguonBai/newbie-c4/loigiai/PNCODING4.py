import sys
d=sys.stdin.read().split(); n=int(d[0])
print(''.join(' ' if int(x)==27 else chr((23-int(x))%26+97) for x in d[1:1+n]))
