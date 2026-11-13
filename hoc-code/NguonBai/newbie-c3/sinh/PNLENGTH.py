import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

def g(n,L):return "%d\n"%n+"".join("%d %d\n"%(R(-L,L),R(-L,L)) for _ in range(n))
T=["1\n5 -7\n","2\n0 0\n0 2\n","2\n-1000000 -1000000\n1000000 1000000\n","3\n0 0\n3 4\n3 4\n","4\n0 0\n0 0\n0 0\n0 0\n",g(5,10),g(10,100),g(100,10**6),g(1000,10**6),g(2,10**6),g(12000,10**6),g(18000,10**6),g(60000,1),
"%d\n"%16000+"".join("%d %d\n"%((-1)**i*10**6,(-1)**i*10**6) for i in range(16000)),g(7,3)]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
