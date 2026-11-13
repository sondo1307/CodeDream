import sys
def main():
    d=sys.stdin.buffer.read().split();q=int(d[0]);i=1;st=[];o=[]
    for _ in range(q):
        t=d[i];i+=1
        if t==b'1':st.append(d[i]);i+=1
        elif t==b'2':
            if st:st.pop()
        else:o.append(st[-1].decode() if st else '-1')
    sys.stdout.write('\n'.join(o)+('\n' if o else ''))
main()
