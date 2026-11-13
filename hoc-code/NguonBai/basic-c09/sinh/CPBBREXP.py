import random,json
random.seed(254);T=[]
R=lambda n,al='()[]{}':''.join(random.choice(al) for _ in range(n))
def bal(n):
    s='';st=[]
    while len(s)+len(st)<n or st:
        if st and (len(s)+len(st)>=n or random.random()<0.5): s+={'(':')','[':']','{':'}'}[st.pop()]
        else: c=random.choice('([{');st.append(c);s+=c
    return s
for s in ['(])({(})(','(','}','()','([)]','{[(',')]}',R(8),R(15),bal(30),R(50),bal(200),R(200),')'*100+'('*100,bal(150)[:140]+R(60)]:
    T.append(s+'\n')
print(json.dumps(T))
