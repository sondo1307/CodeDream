import json,random,subprocess,os
random.seed(121)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
T=["0\n","1\n","2\n","3\n","9\n","999950884\n","999950883\n","999950885\n","1000000000\n","998001\n","998000\n","%d\n"%(31622**2+1),"144\n","145\n","2147395600\n".replace("2147395600","999824400")]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSQRNUM1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSQRNUM1.json','w'),indent=1)
print('PNSQRNUM1',[o.strip().replace(chr(10),'/') for _,o in out])
