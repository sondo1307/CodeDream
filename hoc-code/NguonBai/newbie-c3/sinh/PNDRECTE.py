import json,random,subprocess,os,sys
random.seed(212)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNDRECTE'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

L=[(1,1),(1,5),(5,1),(2,2),(2,5),(5,2),(3,3),(5,6),(100,100),(100,1),(1,100),(R(1,100),R(1,100)),(R(1,100),R(1,100)),(3,10),(10,3)]
T+=["%d %d\n"%x for x in L]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
