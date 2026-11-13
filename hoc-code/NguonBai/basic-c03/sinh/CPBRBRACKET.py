import random,json,sys
sys.setrecursionlimit(100000)
random.seed(65);T=[]
def nums(s):
    st=[];res=[0]*len(s);o=[]
    for i,c in enumerate(s):
        if c=='(': st.append(i)
        else: j=st.pop(); res[j]=i-j-1
    return [res[i] for i,c in enumerate(s) if c=='(']
def t(s): a=nums(s); T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
def rnd(n):
    # random valid sequence of n pairs
    s=[];op=0;cl=0
    while op<n or cl<op:
        if op<n and (cl==op or random.random()<0.5): s.append('(');op+=1
        else: s.append(')');cl+=1
    return ''.join(s)
t('()');t('(())');t('()()');t('((()))(())()()');t('('*20+')'*20);t('()'*20);t('(()(()))((()))')
for _ in range(5): t(rnd(random.randint(3,30)))
t(rnd(10000));t('('*10000+')'*10000);t('()'*10000)
print(json.dumps(T))
