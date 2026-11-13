import sys
n=int(sys.stdin.read())
print(['GREEN','RED','YELLOW'][(n-1)%3])
