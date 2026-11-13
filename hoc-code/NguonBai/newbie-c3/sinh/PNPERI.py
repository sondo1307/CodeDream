import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

def poly(n,r,cx=0,cy=0,dec=2):
    if n==1:return "1\n%.*f %.*f\n"%(dec,cx,dec,cy)
    an=sorted(set(round(random.uniform(0,2*math.pi),6) for _ in range(n)),reverse=True)
    while len(an)<n: an=sorted(set(an+[round(random.uniform(0,2*math.pi),6)]),reverse=True)
    return "%d\n"%n+"".join("%.*f %.*f\n"%(dec,cx+r*math.cos(a),dec,cy+r*math.sin(a)) for a in an)
T=["1\n3.5 -2\n","2\n0 0\n3 4\n","3\n0 0\n0 1\n1 0\n","4\n0 0\n0 1.5\n1 1.5\n1 0\n","4\n-1000000 -1000000\n-1000000 1000000\n1000000 1000000\n1000000 -1000000\n",
poly(5,10),poly(6,100.5,3,4,3),poly(10,1000),poly(100,10**5,-5,5),poly(1000,9*10**5),poly(3,0.5,0,0,4),poly(20,1,0,0,1),poly(9000,9.5*10**5),poly(14000,9.9*10**5),poly(8,500000,100,-200)]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
