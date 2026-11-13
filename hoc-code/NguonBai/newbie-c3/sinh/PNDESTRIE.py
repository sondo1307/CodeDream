import json,random,subprocess,os,sys
random.seed(213)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNDESTRIE'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

T+=["%d\n"%x for x in [1,2,3,4,5,7,10,50,99,100,R(1,100),R(1,100),6,8,20]]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
