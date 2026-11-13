import random,json
random.seed(74);T=[]
P=['()','[]','{}']
def good(n):
    if n==0:return ''
    k=random.randint(0,n-1);p=random.choice(P);return p[0]+good(k)+p[1]+good(n-1-k)
def good2(n):
    st=[];s=[];o=0
    while o<n or st:
        if o<n and (not st or random.random()<0.5):p=random.choice(P);st.append(p[1]);s.append(p[0]);o+=1
        else:s.append(st.pop())
    return ''.join(s)
def mut(s):
    s=list(s);i=random.randrange(len(s));s[i]=random.choice('()[]{}');return ''.join(s)
for s in ['()','([)]',']','{','([{}])','(]','{[]}(){}[[]]','((([]))']:T.append(s+'\n')
for k in range(5):
    g=good(random.randint(3,30));T.append((g if k%2 else mut(g))+'\n')
T.append(good2(100000)+'\n')
g=good2(100000);T.append(g[:-1]+('}' if g[-1]!='}' else ')')+'\n')
print(json.dumps(T))
