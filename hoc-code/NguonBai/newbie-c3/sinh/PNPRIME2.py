import json,random,subprocess,os,sys
random.seed(199)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNPRIME2'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

T+=["%d\n"%x for x in [1,2,3,4,10,11,100,1000,9973,9999,10000,R(1,10**4),R(1,10**4),R(1,100),7919]]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
