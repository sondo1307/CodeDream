import json,random,subprocess,os,sys
random.seed(200)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNPRIME3'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

T+=["%d\n"%x for x in [2,3,4,10,100,1000,9973,99991,99990,100000,R(2,10**5),R(2,10**5),R(2,1000),1328,31398]]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
