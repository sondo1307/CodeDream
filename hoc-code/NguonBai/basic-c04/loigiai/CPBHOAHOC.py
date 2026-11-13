import sys
s=sys.stdin.readline().strip();w={'C':12,'H':1,'O':16};st=[0]
for c in s:
    if c in w:st[-1]+=w[c];last=w[c]
    elif c=='(':st.append(0)
    elif c==')':last=st.pop();st[-1]+=last
    else:st[-1]+=last*(int(c)-1)
print(st[0])
