import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

def poly(n,r,cx=0,cy=0,dec=2):
    an=set()
    while len(an)<n: an.add(round(random.uniform(0,2*math.pi),5))
    an=sorted(an,reverse=True)
    return "%d\n"%n+"".join("%.*f %.*f\n"%(dec,cx+r*math.cos(a),dec,cy+r*math.sin(a)) for a in an)
T=["3\n0 0\n0 1\n1 0\n","4\n0 0\n0 1\n1 1\n2 0\n","4\n-1000 -1000\n-1000 1000\n1000 1000\n1000 -1000\n","3\n-1000 -1000\n1000 1000\n1000 -1000\n","3\n0.5 0.5\n0.5 1.5\n1.25 0.5\n",
poly(3,10),poly(4,100,1,2),poly(5,7.5,0,0,3),poly(10,500),poly(50,999),poly(100,999),poly(100,1),poly(7,300,-400,500),poly(20,50.25,10,10,1),poly(100,600,200,-200)]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
