import sys
lines = sys.stdin.read().split('\n')
ds = lines[0].split()
x = lines[1].strip() if len(lines) > 1 else ''
con = [t for t in ds if t != x]
print(' '.join(con) if con else 'Rong')
