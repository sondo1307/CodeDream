import sys
s=sys.stdin.readline().strip()
out=[];c=1
for ch in s:
    if ch.isdigit(): c=int(ch)
    else: out.append(ch*c);c=1
sys.stdout.write("".join(out)+"\n")
