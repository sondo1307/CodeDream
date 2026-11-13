import random,json
random.seed(252);T=[]
def cnt(s,r0,r1):
    rows=(r0,r1);n=len(r0)
    f=[[1 if rows[r][p]==s[0] else 0 for p in range(n)] for r in range(2)]
    for k in range(1,len(s)):
        g=[[0]*n for _ in range(2)]
        for r in range(2):
            acc=0
            for p in range(n):
                if rows[r][p]==s[k]: g[r][p]=acc
                acc+=f[1-r][p]
        f=g
    return sum(f[0])+sum(f[1])
def t(s,a,b):
    assert cnt(s,a,b)<2**63
    T.append('%s\n%s\n%s\n'%(s,a,b))
R=lambda n,al='RINGS':''.join(random.choice(al) for _ in range(n))
t('RGS','RINGSR','GRGGNS');t('R','RRRRR','RRRRR');t('RINGS','RINGS','RINGS');t('S','RRRRR','GGGGG');t('RRRRRR','RRRRR','RRRRR')
t(R(3),R(6),R(6));t(R(4,'RG'),R(10,'RG'),R(10,'RG'));t(R(5),R(20),R(20))
while True:
    s,a,b=R(10,'RG'),R(100,'RG'),R(100,'RG')
    if 10**10<cnt(s,a,b)<2**63: t(s,a,b);break
t('R'*8,'R'*100,'R'*100)
t(R(30),R(100),R(100));t(R(60,'RG'),R(100,'RG'),R(100,'RG'))
t('RG'*5,'RG'*50,'GR'*50)
t(R(12,'RI'),R(100,'RI'),R(100,'RI'))
t('N',R(100),R(100))
print(json.dumps(T))
