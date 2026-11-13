import sys
l=sys.stdin.read().split('\n')
a=l[0].rstrip('\r'); b=l[1].rstrip('\r') if len(l)>1 else ''
print(len(set(a)&set(b)))
