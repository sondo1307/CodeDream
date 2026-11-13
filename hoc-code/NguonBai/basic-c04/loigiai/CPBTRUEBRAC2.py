import sys
s=sys.stdin.readline().strip();m={')':'(',']':'[','}':'{'};st=[];g=True
for c in s:
    if c in '([{':st.append(c)
    elif c in m:
        if not st or st[-1]!=m[c]:g=False;break
        st.pop()
print('YES' if g and not st else 'NO')
