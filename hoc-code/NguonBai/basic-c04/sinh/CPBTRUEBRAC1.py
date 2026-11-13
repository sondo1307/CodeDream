import random,json
random.seed(73);T=[]
def t(L):T.append('%d\n%s\n'%(len(L),'\n'.join(L)))
def good(n):
    s=[];o=0
    for i in range(2*n):
        if o<n and (random.random()<0.5 or i-o>=o): s.append('(');o+=1
        else: s.append(')')
    return ''.join(s)
def mut(s):
    s=list(s);i=random.randrange(len(s));s[i]='(' if s[i]==')' else ')';return ''.join(s)
t(['()']);t([')(']);t(['(','(',')']);t(['()()','(())','((()))',')()(','(()']);t(['((()))'*3,'())(()'])
for k in range(7):
    L=[]
    for _ in range(random.randint(1,20)):
        g=good(random.randint(1,15));L.append(g if random.random()<0.5 else mut(g))
    t(L)
t([good(140000)]); t(['('*140000+')'*139999+'(']); 
L=[];  
for i in range(100):L.append(good(1200) if i%2 else mut(good(1200)))
t(L)
print(json.dumps(T))
